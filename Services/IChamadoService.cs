using OS_Engenharia.Models;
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
        /// Abre um novo chamado com as informações de usuário, categoria e localização informadas.
        /// </summary>
        /// <param name="usuarioId">O identificador do usuário que está abrindo o chamado.</param>
        /// <param name="categoriaId">O identificador da categoria do chamado.</param>
        /// <param name="andar">O andar em que ocorreu o problema.</param>
        /// <param name="sala">A sala em que ocorreu o problema.</param>
        /// <param name="descricao">A descrição detalhada do problema.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AbrirChamadoAsync(int usuarioId, int categoriaId, int andar, string sala, string descricao);
        
        /// <summary>
        /// Reabre o chamado especificado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado a ser reaberto.</param>
        /// <param name="usuarioId">Identificador do usuário que realizou a reabertura.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task ReabrirChamadoAsync(int chamadoId, int usuarioId);
        
        /// <summary>
        /// Registra a avaliação de um chamado.
        /// </summary>
        /// <param name="chamadoId">O identificador do chamado avaliado.</param>
        /// <param name="estrelas">A quantidade de estrelas atribuída ao chamado.</param>
        /// <param name="comentario">O comentário opcional sobre o chamado.</param>
        /// <param name="usuarioId">O identificador do usuário que avaliou o chamado.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AvaliarChamadoAsync(int chamadoId, int estrelas, string? comentario, int usuarioId);
        
        /// <summary>
        /// Cancela o chamado especificado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado a cancelar.</param>
        /// <param name="usuarioId">Identificador do usuário que solicita o cancelamento.</param>
        /// <param name="isGestor">Indica se o usuário solicitante é gestor.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task CancelarChamadoAsync(int chamadoId, int usuarioId, bool isGestor);
    }
}
