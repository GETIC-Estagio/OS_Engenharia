using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.Gestor
{
    /// <summary>
    /// Fornece operações para listar e atribuir chamados.
    /// </summary>
    /// <remarks>Atribui chamados a técnicos e gestores e mantém o histórico de atualizações.</remarks>
    public class AtribuirChamadosService : IAtribuirChamadosService
    {
        private readonly DefaultContext _context;

        public AtribuirChamadosService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todos os chamados.
        /// </summary>
        /// <returns>Uma tupla contendo os chamados da página solicitada, o total de chamados correspondentes aos filtros e o
        /// número da página atual.</returns>
        public async Task<(List<ListarAtribuirChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
            string? busca, EnumStatusChamado? status, int? categoria, EnumPrioridade? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? dataFim,
            int pagina, int itensPorPagina, CancellationToken ct)
        {
            IQueryable<ChamadoModel> consulta = _context.Chamados;

            if (status is not null)
                consulta = consulta.Where(c => c.StatusChamado == status);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            if (categoria is not null)
                consulta = consulta.Where(c => c.CategoriaId == categoria);

            if (prioridade is not null)
                consulta = consulta.Where(c => c.Prioridade == prioridade);

            if (tecnico is not null)
                consulta = consulta.Where(c => c.TecnicoId == tecnico);

            if (dataInicio is not null)
            {
                var inicio = dataInicio.Value.Date;
                consulta = consulta.Where(c => c.DataCriacao.Date >= inicio);
            }

            if (dataFim is not null)
            {
                var fim = dataFim.Value.Date;
                consulta = consulta.Where(c => c.DataCriacao.Date <= fim);
            }

            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new ListarAtribuirChamadosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Andar = c.Andar,
                    Sala = c.Sala,
                    Status = c.StatusChamado,
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico != null
                    ? c.Tecnico.Nome
                    : null,
                    Atribuir = c.Tecnico == null,
                    Concluido = c.DataConclusao != null,
                    Prioridade = c.Prioridade
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }

        /// <summary>
        /// Obtém os detalhes de um chamado.
        /// </summary>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        public async Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, CancellationToken ct)
        {
            return await _context.Chamados
                .AsNoTracking()
                .Where(c => c.Id == chamadoId)
                .Select(c => new DetalhesChamadoSharedViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Status = c.StatusChamado.ToString(),
                    Prioridade = c.Prioridade,
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico != null ? c.Tecnico.Nome : null,
                    Gestor = c.Gestor != null ? c.Gestor.Nome : null,
                    AbertoEm = c.DataCriacao,
                    ConcluidoEm = c.DataConclusao,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria.Nome,
                    Andar = (int)c.Andar,
                    Sala = c.Sala,
                    Historico = c.Historico
                        .OrderByDescending(h => h.DataCriacao)
                        .Select(h => new HistoricoChamadosSharedViewModel
                        {
                            Status = h.StatusChamado.ToString(),
                            Data = h.DataCriacao,
                            Responsavel = h.Responsavel.Nome,
                            Descricao = h.Descricao
                        })
                        .ToList(),
                    Avaliacao = c.Avaliacao == null ? null : new AvaliacaoChamadosSharedViewModel
                    {
                        Estrelas = c.Avaliacao.Estrelas,
                        Comentario = c.Avaliacao.Comentario
                    }
                })
                .FirstOrDefaultAsync(ct);
        }

        /// <summary>
        /// Atribui ou reatribui um chamado ao técnico e registra a atribuição no histórico.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task AtribuirChamadosAsync(int gestorId, AtribuirChamadoViewModel model, CancellationToken ct)
        {
            var chamado = await _context.Chamados.FindAsync([model.ChamadoId], ct)
                ?? throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");

            var tecnicoAnteriorId = chamado.TecnicoId;
            var reatribuicao = tecnicoAnteriorId is not null;

            var podeAtribuir = reatribuicao
                ? chamado.StatusChamado is EnumStatusChamado.Atribuido or EnumStatusChamado.EmAtendimento or EnumStatusChamado.AguardandoTerceiros
                : chamado.StatusChamado is EnumStatusChamado.Aberto;

            if (!podeAtribuir)
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Este chamado não pode ser cancelado");

            if (reatribuicao && tecnicoAnteriorId == model.Tecnico)
                throw new RegraInvalidaException(nameof(model.Tecnico), "O chamado já está com esse técnico");

            var motivo = string.IsNullOrWhiteSpace(model.Motivo) ? null : model.Motivo.Trim();

            if (reatribuicao && motivo is null)
                throw new RegraInvalidaException(nameof(model.Motivo), "Informe o motivo da reatribuição");

            var tecnicoValido = await _context.Usuarios.AnyAsync(u =>
                u.Id == model.Tecnico && u.Perfil == EnumPerfil.Tecnico && u.Status == EnumStatus.Ativo, ct);

            if (!tecnicoValido)
                throw new RegraInvalidaException(nameof(model.Tecnico), "Técnico inválido");

            if ((model.Prazo is null) == (model.PrazoPadrao is null))
                throw new RegraInvalidaException(nameof(model.Prazo), "Informe um prazo ou um prazo padrão");

            var prazo = model.Prazo;

            if (model.PrazoPadrao is not null)
            {
                var dias = await _context.Prazos
                    .Where(p => p.Id == model.PrazoPadrao && p.GestorId == gestorId)
                    .Select(p => (int?)p.Dias)
                    .FirstOrDefaultAsync(ct)
                    ?? throw new RegraInvalidaException(nameof(model.PrazoPadrao), "Prazo padrão não encontrado");

                prazo = DateTime.Today.AddDays(dias);
            }

            string? descricao = null;

            if (reatribuicao)
            {
                var tecnicoAnterior = await _context.Usuarios
                    .Where(u => u.Id == tecnicoAnteriorId)
                    .Select(u => u.Nome)
                    .FirstAsync(ct);

                descricao = $"Reatribuído (antes: {tecnicoAnterior}). {motivo}";
            }

            chamado.TecnicoId = model.Tecnico;
            chamado.GestorId = gestorId;
            chamado.StatusChamado = EnumStatusChamado.Atribuido;
            chamado.DataAtualizacao = DateTime.Now;
            chamado.Prioridade = model.Prioridade;
            chamado.Prazo = prazo;

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusChamado = EnumStatusChamado.Atribuido,
                ResponsavelId = gestorId,
                DataCriacao = DateTime.Now,
                Descricao = descricao
            };

            _context.Add(historico);
            await _context.SaveChangesAsync(ct);
        }

        public async Task<bool> CarregarTelaAtribuicaoAsync(AtribuirChamadosPaginasViewModel model, int gestorId,
            bool preencherValores, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .AsNoTracking()
                .Where(c => c.Id == model.ChamadoId)
                .Select(c => new
                {
                    c.Protocolo,
                    c.TecnicoId,
                    TecnicoNome = c.Tecnico != null ? c.Tecnico.Nome : null,
                    c.Prioridade,
                    c.Prazo
                })
                .FirstOrDefaultAsync(ct);

            if (chamado is null)
                return false;

            model.Protocolo = chamado.Protocolo;
            model.Retribuicao = chamado.TecnicoId is not null;
            model.TecnicoAtual = chamado.TecnicoNome;

            if (preencherValores)
            {
                model.Prioridade = chamado.Prioridade;
                model.Prazo = chamado.Prazo;
            }

            var statusAbertos = new[]
            {
                EnumStatusChamado.Atribuido,
                EnumStatusChamado.EmAtendimento,
                EnumStatusChamado.AguardandoTerceiros
            };

            model.Tecnicos = await _context.Usuarios
                .AsNoTracking()
                .Where(u => u.Perfil == EnumPerfil.Tecnico
                         && u.Status == EnumStatus.Ativo
                         && u.Id != chamado.TecnicoId)
                .OrderBy(u => u.Nome)
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.Nome + " (" + u.ChamadosComoTecnico!.Count(c => statusAbertos.Contains(c.StatusChamado)) + " em aberto)"
                })
                .ToListAsync(ct);

            model.PrazosPadrao = await _context.Prazos
                .AsNoTracking()
                .Where(p => p.GestorId == gestorId)
                .OrderBy(p => p.Dias)
                .Select(p => new SelectListItem
                {
                    Value = p.Id.ToString(),
                    Text = p.Nome + " (" + p.Dias + " dias)"
                })
                .ToListAsync(ct);

            return true;
        }
    }
}