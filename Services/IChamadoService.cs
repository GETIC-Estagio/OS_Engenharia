using OS_Engenharia.Models;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services
{
    public interface IChamadoService
    {
        Task<(List<ChamadoLinhaViewModel>, int total, int paginaAtual)> ListarChamadoUsuarioAsync(
            int usuarioId, string? busca, int status, int pagina, int itensPorPagina, CancellationToken ct);
        Task AbrirChamadoAsync(int usuarioId, int categoriaId, int andar, string sala, string descricao);
        Task ReabrirChamadoAsync(int chamadoId, int usuarioId);
        Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId);
        Task CancelarChamadoAsync(int chamadoId, int usuarioId, bool isGestor);
    }
}
