using OS_Engenharia.Models.Entities;

namespace OS_Engenharia.Services.Tecnico
{
    public interface IChamadosAtribuidosService
    {
        Task<List<ChamadoModel>> ListarChamadoAtribuidosAsync(int tecnicoId);
        Task AtualizarAndamentoAsync(int chamadoId, int tecnicoId, int statusId, string? descricao);
    }
}
