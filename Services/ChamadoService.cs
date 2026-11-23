using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Models;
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
        /// Lista os chamados associados ao usuário informado, com filtros e paginação.
        /// </summary>
        /// <remarks>Os resultados são ordenados pela data de atualização, em ordem decrescente, e pela
        /// identificação, em ordem decrescente.</remarks>
        /// <param name="usuarioId">Identificador do usuário solicitante.</param>
        /// <param name="busca">Texto usado para buscar chamados pelo protocolo ou pela sala.</param>
        /// <param name="status">Identificador do status para filtrar os chamados. Use zero para listar todos.</param>
        /// <param name="pagina">Número da página solicitada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tupla contendo a lista de chamados da página, o total de registros encontrados e a página atual.</returns>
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

        public async Task AbrirChamadoAsync(int usuarioId, int categoriaId, int andar, string sala,
            string descricao)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync();

            var protocolo = await ProximoNumeroProtocoloAsync(DateTime.Now.Year);

            var chamado = new ChamadoModel
            {
                SolicitanteId = usuarioId,
                CategoriaId = categoriaId,
                Andar = andar,
                Sala = sala,
                Descricao = descricao,
                Protocolo = protocolo,
                StatusOSId = 1
            };

            _context.Add(chamado);
            await _context.SaveChangesAsync();

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = chamado.SolicitanteId
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();

            await transacao.CommitAsync();
        }

        public async Task ReabrirChamadoAsync(int chamadoId, int usuarioId)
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

        public async Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId)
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

        public async Task CancelarChamadoAsync(int chamadoId, int usuarioId, bool isGestor = false)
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
