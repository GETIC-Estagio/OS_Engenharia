using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using OS_Engenharia.Data;
using OS_Engenharia.Models;
using static System.Runtime.InteropServices.JavaScript.JSType;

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
                StatusOSId = 1 //criar status depois
            };

            _context.Add(chamado);
            await _context.SaveChangesAsync();
            await transacao.CommitAsync();
        }
        
        //Verificar como fica historico depois
        public async Task ReabrirChamadoAsync(int chamadoId)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            chamado.StatusOSId = 1; // criar status depois

            await _context.SaveChangesAsync();
        }

        public async Task AvaliarChamadoAsync(int chamadoId)
        {
            
        }

        //Verificar como fica historico depois
        public async Task CancelarChamadoAsync(int chamadoId)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            chamado.StatusOSId = 2; // criar status depois

            await _context.SaveChangesAsync();
        }
    }
}
