using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.ChamadosAtribuidos
{
    /// <summary>
    /// Representa uma linha resumida de um chamado atribuido.
    /// </summary>
    public class ListarChamadosAtribuidosLinhaViewModel : ListarChamadoLinhaSharedViewModel
    {
        public bool Atualizar { get; set; } = true;
    }
}