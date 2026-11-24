using OS_Engenharia.Models;
using OS_Engenharia.Models.ViewModel.AbrirChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services
{
    /// <summary>
    /// Define as operações de gerenciamento de chamados disponíveis a todos os usuário.
    /// </summary>
    public interface IChamadoService
    {
        /// <summary>
        /// Lista os chamados associados a um usuário com filtros de busca e status, aplicando paginação.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário cujos chamados serão listados.</param>
        /// <param name="busca">Texto usado para filtrar os chamados.</param>
        /// <param name="status">Status usado para filtrar os chamados.</param>
        /// <param name="pagina">Número da página a ser retornada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação.</param>
        /// <returns>Uma tupla contendo a lista de chamados da página solicitada, o total de chamados encontrados e o número da
        /// página atual.</returns>
        Task<(List<ChamadoLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarChamadoUsuarioAsync(
            int usuarioId, string? busca, int status, int pagina, int itensPorPagina, CancellationToken ct);
   
        /// <summary>
        /// Abre um novo chamado.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário que abriu o chamado.</param>
        /// <param name="model">Dados utilizados para abrir o chamado.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona. O resultado contém o identificador do chamado aberto.</returns>
        Task <int> AbrirChamadoAsync(int usuarioId, AbrirChamadoViewModel model, CancellationToken ct);

        Task<int> DetalhesChamadoAsync(int usuarioId, int chamadoId, CancellationToken ct);

        Task ReabrirChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct);

        Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId, CancellationToken ct);

        Task CancelarChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct, bool isGestor);
    }
}
