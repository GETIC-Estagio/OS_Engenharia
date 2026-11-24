using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models;
using OS_Engenharia.Models.ViewModel.AbrirChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services
{
    /// <summary>
    /// Fornece operações relacionadas aos chamados de manutenção.
    /// </summary>
    public class ChamadoService : IChamadoService
    {
        private readonly DefaultContext _context;

        public ChamadoService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista os chamados associados a um usuário com filtros de busca e status, aplicando paginação.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário cujos chamados serão listados.</param>
        /// <param name="busca">Texto usado para filtrar os chamados.</param>
        /// <param name="status">Status usado para filtrar os chamados.</param>
        /// <param name="pagina">Número da página a ser retornada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação.</param>
        /// <returns>Uma tupla contendo a lista de chamados da página solicitada, o total de chamados encontrados e o número da
        /// página atual.</returns>
        public async Task<(List<ChamadoLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarChamadoUsuarioAsync(
            int usuarioId, string? busca, int status, int pagina, int itensPorPagina, CancellationToken ct)
        {
            var consulta = _context.Chamados.Where(c => c.SolicitanteId == usuarioId);

            // status = 0
            // mostra todos
            if (status != 0)
                consulta = consulta.Where(c => c.StatusOSId == status);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new ChamadoLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Local = c.Andar + "º andar · " + c.Sala,
                    Status = c.StatusOS.Nome,
                    Prazo = c.Prazo,
                    Atualizacao = c.DataAtualizacao,
                    Confirmar = c.StatusOS.PermiteConfirmacao
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }

        /// <summary>
        /// Obtém o próximo número sequencial de protocolo para o ano informado.
        /// </summary>
        /// <remarks>Incrementa atomicamente o contador existente ou inicia um novo contador para o
        /// ano.</remarks>
        /// <param name="ano">Ano associado ao número do protocolo.</param>
        /// <returns>Um número de protocolo no formato "ano-número", com quatro dígitos no valor sequencial.</returns>
        private async Task<string> ProximoNumeroProtocoloAsync(int ano)
        {
            return await _context.Database
                .SqlQuery<string>($"""
                insert into "os_tbContadorProtocolo" ("iAno", "iUltimoNumero")
                values ({ano}, 1)
                on conflict ("iAno")
                do update set "iUltimoNumero" = "os_tbContadorProtocolo"."iUltimoNumero" + 1
                returning "iAno"::text || '-' || lpad("iUltimoNumero"::text, 4, '0') as "Value"
                """)
                .SingleAsync();
        }

        /// <summary>
        /// Abre um novo chamado.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário que abriu o chamado.</param>
        /// <param name="model">Dados utilizados para abrir o chamado.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona. O resultado contém o identificador do chamado aberto.</returns>
        public async Task<int> AbrirChamadoAsync(int usuarioId, AbrirChamadoViewModel model, CancellationToken ct)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(ct);

            var protocolo = await ProximoNumeroProtocoloAsync(DateTime.Now.Year);

            if (!await _context.Categorias.AnyAsync(c => c.Id == model.CategoriaId, ct))
            {
                throw new RegraInvalidaException(nameof(model.CategoriaId),"Categoria Inválida");
            }
            
            var chamado = new ChamadoModel
            {
                SolicitanteId = usuarioId,
                CategoriaId = model.CategoriaId,
                Andar = model.Andar,
                Sala = model.Sala,
                Descricao = model.Descricao,
                Protocolo = protocolo
                //Status é default aberto( = 1)
            };

            _context.Add(chamado);
            await _context.SaveChangesAsync(ct);

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = chamado.SolicitanteId
            };

            _context.Add(historico);
            await _context.SaveChangesAsync(ct);

            await transacao.CommitAsync(ct);

            return chamado.Id;
        }


        public async Task ReabrirChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            if (chamado.SolicitanteId != usuarioId)
            {
                throw new UnauthorizedAccessException("Você não pode reabrir esse chamado.");
            }

            chamado.StatusOSId = 1;

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = chamado.SolicitanteId
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();
        }


        public async Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId, CancellationToken ct)
        {

            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            if (chamado.SolicitanteId != usuarioId)
            {
                throw new UnauthorizedAccessException("Você não pode avaliar esse chamado.");
            }

            var avaliacao = new AvaliacaoModel
            {
                ChamadoId = chamadoId,
                Estrelas = estrelas,
                Comentario = comentario
            };
            _context.Add(avaliacao);
            await _context.SaveChangesAsync();
        }


        public async Task CancelarChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct, bool isGestor = false)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            if (chamado.SolicitanteId != usuarioId && !isGestor)
            {
                throw new UnauthorizedAccessException("Você não pode cancelar esse chamado.");
            }

            chamado.StatusOSId = 5;

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = usuarioId
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();
        }
    }
}
