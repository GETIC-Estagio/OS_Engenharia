using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Models;

namespace OS_Engenharia.Services
{
    public class ChamadoService : IChamadoService
    {
        private readonly DefaultContext _context;

        public ChamadoService(DefaultContext context)
        {
            _context = context;
        }
        public async Task<List<ChamadoModel>> ListarChamadoUsuarioAsync(int usuarioId)
        {
            return await _context.Chamados
                .Where(c => c.SolicitanteId == usuarioId)
                .ToListAsync();
        }
        
        private async Task<string> ProximoNumeroProtocoloAsync(int ano)
        {
            return await _context.Database
                .SqlQuery<string>($"""
                insert into "os_tbContadorProtocolo" ("iAno", "iUltimoNumero")
                values ({ano}, 1)
                on conflict ("iAno")
                do update set "iUltimoNumero" = "os_tbContadorProtocolo"."iUltimoNumero" + 1
                returning "iAno"::text || '-' || lpad("iUltimoNumero"::text, 6, '0') as "Value"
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
                ResponsavelId = chamado.SolicitanteId,
                DataCriacao = DateTime.UtcNow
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
                ResponsavelId = chamado.SolicitanteId,
                DataCriacao = DateTime.UtcNow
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

            if(chamado.SolicitanteId != usuarioId && !isGestor)
            {
                throw new UnauthorizedAccessException("Você não pode cancelar esse chamado.");
            }

            chamado.StatusOSId = 5;
            
            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = usuarioId,
                DataCriacao = DateTime.UtcNow
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();
        }
    }
}
