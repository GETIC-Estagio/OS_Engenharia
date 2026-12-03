using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    public class ListarAtribuirChamadosLinhaViewModel : ListarChamadoLinhaSharedViewModel
    {
        public string Solicitante { get; set; } = null!;
        public string? Tecnico { get; set; }
        public bool Atribuir { get; set; }
        public bool Visualizar { get; set; } = true;
    }
}
