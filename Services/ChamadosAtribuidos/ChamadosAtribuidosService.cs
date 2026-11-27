using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Models;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Services.Tecnico
{
    public class ChamadosAtribuidosService : IChamadosAtribuidosService
    {
        private readonly DefaultContext _context;

        public ChamadosAtribuidosService(DefaultContext context)
        {
            _context = context;
        }

        public async Task<List<ChamadoModel>> ListarChamadoAtribuidosAsync(int tecnicoId)
        {
            return await _context.Chamados
                .Where(c => c.TecnicoId == tecnicoId)
                .ToListAsync();
        }

        public async Task AtualizarAndamentoAsync(int chamadoId, int tecnicoId, int statusId, string? descricao)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

            if (chamado.TecnicoId != tecnicoId)
            {
                throw new UnauthorizedAccessException("Você não tem acesso a esse chamado.");
            }

            //status de concluído
            if(statusId == 4)
            {
                chamado.DataConclusao = DateTime.UtcNow;
            }

            chamado.StatusOSId = statusId;
            chamado.DataAtualizacao = DateTime.UtcNow;

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = statusId,
                ResponsavelId = tecnicoId,
                DataCriacao = DateTime.UtcNow,
                Descricao = descricao
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();
        }
    }
}
