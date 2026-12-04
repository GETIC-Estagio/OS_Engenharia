using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Models.ViewModel.MeusChamados;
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
        /// <param name="busca">Texto usado para filtrar chamados pelo protocolo ou pela sala.</param>
        /// <param name="status">Status usado para filtrar os chamados, ou null para incluir todos os status.</param>
        /// <param name="categoria">Categoria usada para filtrar os chamados, ou null para incluir todas as categorias.</param>
        /// <param name="prioridade">Prioridade usada para filtrar os chamados, ou null para incluir todas as prioridades.</param>
        /// <param name="tecnico">Técnico usado para filtrar os chamados, ou null para incluir chamados atribuídos a todos os técnicos.</param>
        /// <param name="dataInicio">Data inicial usada para filtrar os chamados pela data de criação, ou null para não aplicar limite inicial.</param>
        /// <param name="dataFim">Data final usada para filtrar os chamados pela data de criação, ou null para não aplicar limite final.</param>
        /// <param name="pagina">Número da página a ser retornada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para monitorar a solicitação de cancelamento.</param>
        /// <returns>Uma tupla contendo os chamados da página solicitada, o total de chamados correspondentes aos filtros e o
        /// número da página atual.</returns>
        Task<(List<ListarAtribuirChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
            string? busca, int? status, int? categoria, int? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? datafim,
            int pagina, int itensPorPagina, CancellationToken ct);


        /// <summary>
        /// Obtém os detalhes de um chamado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado.</param>
        /// <param name="ct">Token utilizado para cancelar a operação.</param>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, CancellationToken ct);




        Task AtribuirChamado(int gestorId, AtribuirChamadoViewModel model, CancellationToken ct);






        //Task ReatribuirChamado(int chamadoId, int tecnicoId, int gestorId);
    }
}
