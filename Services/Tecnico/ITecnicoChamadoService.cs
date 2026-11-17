using OS_Engenharia.Models;

namespace OS_Engenharia.Services.Tecnico
{
    public interface ITecnicoChamadoService
    {
        Task<List<ChamadoModel>> ListarChamadoAtribuidosAsync(int tecnicoId);
        Task AtualizarAndamentoAsync(int chamadoId, int tecnicoId, int statusId, string? descricao);
    }
}
