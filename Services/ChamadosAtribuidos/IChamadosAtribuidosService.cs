using OS_Engenharia.Enums;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.ChamadosAtribuidos;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.Tecnico
{
    /// <summary>
    /// Define as operações de gerenciamento de chamados disponíveis aos técnicos.
    /// </summary>
    public interface IChamadosAtribuidosService
    {
        /// <summary>
        /// Lista os chamados atribuídos ao técnico.
        /// </summary>
        /// <returns>Uma tupla contendo a lista paginada de chamados atribuídos, o número total de chamados correspondentes e a
        /// página atual.</returns>
        Task<(List<ListarChamadosAtribuidosLinhaViewModel>, int Total, int PaginaAtual)> ListarChamadoAtribuidosAsync(
            int tecnicoId, string? busca, EnumStatusChamado? status, int? categoria, EnumPrioridade? prioridade, int pagina, int itensPorPagina, CancellationToken ct);

        /// <summary>
        /// Atualiza o andamento de um chamado atribuído ao técnico.
        /// </summary>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        Task AtualizarAndamentoAsync(int tecnicoId, MotivoChamadosAtribuidosViewModel model, CancellationToken ct);

        /// <summary>
        /// Mostra os detalhes de um chamado.
        /// </summary>
        /// <returns>Detalhes do chamado, ou <see langword="null"/> quando nenhum chamado correspondente é encontrado.</returns>
        Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, int tecnicoId, CancellationToken ct);
    }
}
