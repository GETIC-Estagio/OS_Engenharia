using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    /// <summary>
    /// Representa uma linha resumida de um chamado atribuido.
    /// </summary>
    public class ListarMeusChamadosLinhaViewModel : ListarChamadoLinhaSharedViewModel
    {
        public DateTime? Atualizacao { get; set; }
        public bool Confirmar { get; set; } = false;
    }
}
