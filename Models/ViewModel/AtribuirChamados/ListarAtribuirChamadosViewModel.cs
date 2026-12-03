using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    public class ListarAtribuirChamadosViewModel : ListarChamadosSharedViewModel
    {
        public List<ListarAtribuirChamadosLinhaViewModel> Linhas { get; set; } = new();
        public EnumPrioridade? Prioridade { get; set; }
        public int? Categoria { get; set; }

        public int? Tecnico { get; set; }
        public DateTime? DataInicio { get; set; }
        public DateTime? DataFim { get; set; }

    }
}
