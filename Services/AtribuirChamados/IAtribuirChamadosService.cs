using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.Gestor
{
    /// <summary>
    /// Define os serviços disponíveis para atribuição e consulta de chamados.
    /// </summary>
    public interface IAtribuirChamadosService
    {
        /// <summary>
        /// Lista todos os chamados.
        /// </summary>
        /// <returns>Uma tupla contendo os chamados da página solicitada, o total de chamados correspondentes aos filtros e o
        /// número da página atual.</returns>
        Task<(List<ListarAtribuirChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
            string? busca, EnumStatusChamado? status, int? categoria, EnumPrioridade? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? datafim,
            int pagina, int itensPorPagina, CancellationToken ct);

        /// <summary>
        /// Obtém os detalhes de um chamado.
        /// </summary>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir.</returns>
        Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, CancellationToken ct);

        /// <summary>
        /// Atribui ou reatribui um chamado ao técnico e registra a atribuição no histórico.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AtribuirChamadosAsync(int gestorId, AtribuirChamadoViewModel model, CancellationToken ct);

        Task<bool> CarregarTelaAtribuicaoAsync(AtribuirChamadosPaginasViewModel model, int gestorId,
            bool preencherValores, CancellationToken ct);
    }
}
