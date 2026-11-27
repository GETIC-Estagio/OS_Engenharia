using OS_Engenharia.Data;
using OS_Engenharia.Models;
using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Services.Gestor
{
    public class AtribuirChamadosService : IAtribuirChamadosService
    {
        private readonly DefaultContext _context;

        public AtribuirChamadosService(DefaultContext context)
        {
            _context = context;
        }

        public async Task AtribuirChamado(int chamadoId, int tecnicoId, int gestorId)
        {
            var chamado = await _context.Chamados.FindAsync(chamadoId)
                ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");
            
            var tecnico = await _context.Usuarios.FindAsync(tecnicoId)
                ?? throw new KeyNotFoundException($"O técnico de ID: {tecnicoId} não encontrado.");

            chamado.TecnicoId = tecnicoId;
            chamado.GestorId = gestorId;
            chamado.StatusOSId = 2; //atribuido
            chamado.DataAtualizacao = DateTime.UtcNow;

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = 2, //atribuido
                ResponsavelId = gestorId,
                DataCriacao = DateTime.UtcNow
            };

            _context.Add(historico);
            await _context.SaveChangesAsync();
        }
    }
}
