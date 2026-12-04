using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.ChamadosAtribuidos
{
    /// <summary>
    /// Representa uma linha resumida de um chamado atribuido.
    /// </summary>
    public class ListarChamadosAtribuidosLinhaViewModel : ListarChamadoLinhaSharedViewModel
    {
        public EnumPrioridade Prioridade { get; set; }

        // flag para atualizar andamento
        public bool Atualizar { get; set; } = true;
    }
}