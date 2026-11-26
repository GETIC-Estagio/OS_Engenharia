using OS_Engenharia.Models;
using OS_Engenharia.Models.ViewModel.MeusChamados.AbrirChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.AvaliarChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.DetalhesChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.IndexChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.ReabrirChamado;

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

        /// <summary>
        /// Obtém os detalhes de um chamado para o usuário especificado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado.</param>
        /// <param name="usuarioId">Identificador do usuário autorizado a consultar o chamado.</param>
        /// <param name="ct">Token utilizado para cancelar a operação.</param>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        Task<DetalhesChamadoViewModel?> DetalhesChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct);

        /// <summary>
        /// Avalia um chamado concluído do solicitante.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário solicitante.</param>
        /// <param name="model">Dados da avaliação do chamado.</param>
        /// <param name="ct">Token para observar o cancelamento da operação.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AvaliarChamadoAsync(int usuarioId, AvaliarChamadoViewModel model, CancellationToken ct);

        /// <summary>
        /// Reabre um chamado concluído e registra o motivo da reabertura.
        /// </summary>
        /// <param name="usuarioId">Identificador do solicitante responsável pela solicitação.</param>
        /// <param name="model">Dados necessários para reabrir o chamado.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task ReabrirChamadoAsync(int usuarioId, MotivoChamadoViewModel model, CancellationToken ct);

        /// <summary>
        /// Confirma a conclusão de um chamado pertencente ao solicitante e registra a confirmação no histórico.
        /// </summary>
        /// <param name="usuarioId">Identificador do solicitante responsável pela confirmação.</param>
        /// <param name="chamadoId">Identificador do chamado a confirmar.</param>
        /// <param name="ct">Token que cancela a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task ConfirmarChamadoAsync(int usuarioId, int chamadoId, CancellationToken ct);

        /// <summary>
        /// Cancela um chamado solicitado pelo usuário.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário solicitante.</param>
        /// <param name="model">Dados de cancelamento do chamado.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task CancelarChamadoAsync(int usuarioId, MotivoChamadoViewModel model, CancellationToken ct);
    }
}
