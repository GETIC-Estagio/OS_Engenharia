using Microsoft.AspNetCore.Mvc.Rendering;
using OS_Engenharia.Enums;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    /// <summary>
    /// Mostra os dados antigos na tela de reatribuição.
    /// </summary>
    public class AtribuirChamadosPaginasViewModel : AtribuirChamadoViewModel
    {
        public string? TecnicoAtual { get; set; }
        public string Protocolo { get; set; } = null!;
        public bool Retribuicao { get; set; }
        public List<SelectListItem> Tecnicos { get; set; } = new();
        public List<SelectListItem> PrazosPadrao { get; set; } = new();
    }
}
