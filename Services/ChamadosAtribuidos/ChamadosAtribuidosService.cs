using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.ChamadosAtribuidos;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.Tecnico
{
    /// <summary>
    /// Fornece operações relacionadas aos chamados de manutenção relacionadas a técnico.
    /// </summary>
    public class ChamadosAtribuidosService : IChamadosAtribuidosService
    {
        private readonly DefaultContext _context;

        public ChamadosAtribuidosService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista os chamados atribuídos ao técnico.
        /// </summary>
        /// <returns>Uma tupla contendo a lista paginada de chamados atribuídos, o número total de chamados correspondentes e a
        /// página atual.</returns>
        public async Task<(List<ListarChamadosAtribuidosLinhaViewModel>, int Total, int PaginaAtual)> ListarChamadoAtribuidosAsync(
            int tecnicoId, string? busca, EnumStatusChamado? status, int? categoria, EnumPrioridade? prioridade, int pagina, int itensPorPagina, CancellationToken ct)
        {
            var consulta = _context.Chamados.Where(c => c.TecnicoId == tecnicoId);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            if (status is not null)
                consulta = consulta.Where(c => c.StatusChamado == status);

            if (categoria is not null)
                consulta = consulta.Where(c => c.CategoriaId == categoria);

            if (prioridade is not null)
                consulta = consulta.Where(c => c.Prioridade == prioridade);

            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao ?? c.DataCriacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new ListarChamadosAtribuidosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Andar = c.Andar,
                    Sala = c.Sala,
                    Prioridade = (EnumPrioridade)c.Prioridade!, // É obrigatório o gestor ao atribuir colocar prioridade
                    Status = c.StatusChamado,
                    Prazo = c.Prazo,
                    Atualizar = c.DataConclusao != null
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }

        /// <summary>
        /// Atualiza o andamento de um chamado atribuído ao técnico.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task AtualizarAndamentoAsync(int tecnicoId, MotivoChamadosAtribuidosViewModel model, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .Include(c => c.Categoria)
                .FirstOrDefaultAsync(c => c.Id == model.ChamadoId && c.TecnicoId == tecnicoId, ct);

            if (chamado is null)
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");

            if (chamado.DataConclusao is not null)
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado já foi concluído");

            var atual = chamado.StatusChamado;
            var novo = model.Status!.Value;

            var permitido = novo switch
            {
                EnumStatusChamado.EmAtendimento =>
                    atual is EnumStatusChamado.Atribuido or EnumStatusChamado.AguardandoTerceiros,
                
                EnumStatusChamado.AguardandoTerceiros =>
                    atual is EnumStatusChamado.EmAtendimento && chamado.Categoria.PermiteTerceiros,

                EnumStatusChamado.Concluido =>
                    atual is EnumStatusChamado.EmAtendimento or EnumStatusChamado.AguardandoTerceiros,

                _ => false
            };

            if (!permitido)
                throw new RegraInvalidaException(nameof(model.Status), "Esse status não pode ser atribuído a esse chamado.");

            chamado.StatusChamado = novo;
            chamado.DataAtualizacao = DateTime.Now;

            if(novo == EnumStatusChamado.Concluido)
                chamado.DataConclusao = DateTime.Now;

            _context.Add(new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusChamado = novo,
                ResponsavelId = tecnicoId,
                Descricao = string.IsNullOrWhiteSpace(model.Motivo)
                ? null
                : model.Motivo.Trim()
            });

            await _context.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Mostra os detalhes de um chamado.
        /// </summary>
        /// <returns>Detalhes do chamado, ou <see langword="null"/> quando nenhum chamado correspondente é encontrado.</returns>
        public async Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, int tecnicoId, CancellationToken ct)
        {
            return await _context.Chamados
                .AsNoTracking()
                .Where(c => c.Id == chamadoId && c.TecnicoId == tecnicoId)
                .Select(c => new DetalhesChamadoSharedViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Status = c.StatusChamado.ToString(),
                    Prioridade = c.Prioridade,
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico!.Nome,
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
    }
}
