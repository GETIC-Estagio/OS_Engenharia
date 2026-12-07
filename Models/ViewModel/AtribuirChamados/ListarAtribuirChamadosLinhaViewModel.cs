using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    /// <summary>
    /// Representa as informações de um chamado em uma linha da listagem de atribuição.
    /// </summary>
    public class ListarAtribuirChamadosLinhaViewModel : ListarChamadoLinhaSharedViewModel
    {
        public string Solicitante { get; set; } = null!;
        public string? Tecnico { get; set; }
        public bool Atribuir { get; set; }
        public bool Concluido { get; set; }
        public EnumPrioridade? Prioridade { get; set; }
    }
}
