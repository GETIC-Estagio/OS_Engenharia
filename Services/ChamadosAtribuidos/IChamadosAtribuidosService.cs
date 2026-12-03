using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.ChamadosAtribuidos;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services.Tecnico
{
    public interface IChamadosAtribuidosService
    {
        /// <summary>
        /// Lista os chamados atribuídos ao técnico.
        /// </summary>
        /// <param name="tecnicoId">Identificador do técnico responsável pelos chamados.</param>
        /// <param name="busca">Texto usado para filtrar chamados pelo protocolo ou pela sala.</param>
        /// <param name="status">Identificador do status pelo qual os chamados serão filtrados.</param>
        /// <param name="categoria">Identificador da categoria pela qual os chamados serão filtrados.</param>
        /// <param name="prioridade">Identificador da prioridade pela qual os chamados serão filtrados.</param>
        /// <param name="pagina">Número da página solicitada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tupla contendo a lista paginada de chamados atribuídos, o número total de chamados correspondentes e a
        /// página atual.</returns>
        Task<(List<ListarChamadosAtribuidosLinhaViewModel>, int Total, int PaginaAtual)> ListarChamadoAtribuidosAsync(
            int tecnicoId, string? busca, int? status, int? categoria, int? prioridade, int pagina, int itensPorPagina, CancellationToken ct);

        /// <summary>
        /// Atualiza o andamento de um chamado atribuído ao técnico.
        /// </summary>
        /// <param name="tecnicoId">Identificador do técnico responsável pelo chamado.</param>
        /// <param name="model">Dados utilizados para atualizar o status ou concluir o chamado.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AtualizarAndamentoAsync(int tecnicoId, MotivoChamadosAtribuidosViewModel model, CancellationToken ct);

        /// <summary>
        /// Obtém os detalhes de um chamado atribuído ao técnico especificado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado.</param>
        /// <param name="tecnicoId">Identificador do técnico responsável pelo chamado.</param>
        /// <param name="ct">Token que pode ser usado para cancelar a operação assíncrona.</param>
        /// <returns>Detalhes do chamado, ou <see langword="null"/> quando nenhum chamado correspondente é encontrado.</returns>
        Task<DetalhesMeusChamadoViewModel?> DetalhesChamadoAsync(int chamadoId, int tecnicoId, CancellationToken ct);
    }
}
