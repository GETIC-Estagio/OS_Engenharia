using OS_Engenharia.Models;

namespace OS_Engenharia.Services
{
    public interface IChamadoService
    {
        Task<List<ChamadoModel>> ListarChamadoUsuarioAsync(int usuarioId);
        Task AbrirChamadoAsync(int usuarioId, int categoriaId, int andar, string sala, string descricao);
        Task ReabrirChamadoAsync(int chamadoId, int usuarioId);
        Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId);
        Task CancelarChamadoAsync(int chamadoId, int usuarioId, bool isGestor);
    }
}
