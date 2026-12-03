using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services.Gestor
{
    public interface IAtribuirChamadosService
    {
        Task<(List<ListarMeusChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
            string? busca, int? status, int? categoria, int? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? datafim,
            int pagina, int itensPorPagina, CancellationToken ct);

        //Task AtribuirChamado(int chamadoId, int tecnicoId, int gestorId);
        //Task ReatribuirChamado(int chamadoId, int tecnicoId, int gestorId);
    }
}
