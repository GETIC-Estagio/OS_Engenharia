using OS_Engenharia.Models;

namespace OS_Engenharia.Services
{
    public interface IChamadoService
    {
        Task<List<ChamadoModel>> ListarChamadoUsuarioAsync(int usuarioId);
        Task AbrirChamadoAsync(int usuarioId, int categoriaId, int andar, string sala, string descricao);
        Task ReabrirChamadoAsync(int chamadoId);
        Task AvaliarChamadoAsync(int chamadoId);
        Task CancelarChamadoAsync(int chamadoId);
    }
}
