using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    public class AtribuirChamadoViewModel
    {
        [Display(Name = "Chamado")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? ChamadoId { get; set; }

        [Display(Name = "Tecnico")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? Tecnico { get; set; }

        [Display(Name = "Prioridade")]
        [Required(ErrorMessage = "{0} não informado.")]
        [EnumDataType(typeof(EnumPrioridade))]
        public EnumPrioridade? Prioridade { get; set; }

        [Display(Name = "PrazoPadrao")]
        //id do prazo padrão no banco
        public int? PrazoPadrao { get; set; }

        [Display(Name = "Prazo")]
        public DateTime? Prazo { get; set; }
    }
}
