using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.MeusChamados
{
    /// <summary>
    /// Define as operações de gerenciamento de chamados disponíveis a todos os usuário.
    /// </summary>
    public interface IMeusChamadosService
    {
        /// <summary>
        /// Lista os chamados associados a um usuário com filtros de busca e status, aplicando paginação.
        /// </summary>
        /// <returns>Uma tupla contendo a lista de chamados da página solicitada, o total de chamados encontrados e o número da
        /// página atual.</returns>
        Task<(List<ListarMeusChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarChamadoUsuarioAsync(
            int usuarioId, string? busca, EnumStatusChamado? status, int pagina, int itensPorPagina, CancellationToken ct);

        /// <summary>
        /// Abre um novo chamado.
        /// </summary>
        /// <returns>O Id do chamado criado.</returns>
        Task<int> AbrirChamadoAsync(int usuarioId, AbrirMeusChamadosViewModel model, CancellationToken ct);

        /// <summary>
        /// Mostra os detalhes do chamado para o usuário.
        /// </summary>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct);

        /// <summary>
        /// Avalia um chamado concluído do solicitante.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AvaliarChamadoAsync(int usuarioId, AvaliarMeusChamadosViewModel model, CancellationToken ct);

        /// <summary>
        /// Reabre um chamado concluído e registra o motivo da reabertura.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task ReabrirChamadoAsync(int usuarioId, MotivoChamadosSharedViewModel model, CancellationToken ct);

        /// <summary>
        /// Confirma a conclusão de um chamado pertencente ao solicitante.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task ConfirmarChamadoAsync(int usuarioId, int chamadoId, CancellationToken ct);

        /// <summary>
        /// Cancela um chamado solicitado pelo usuário.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task CancelarChamadoAsync(int usuarioId, MotivoChamadosSharedViewModel model, CancellationToken ct);
    }
}
