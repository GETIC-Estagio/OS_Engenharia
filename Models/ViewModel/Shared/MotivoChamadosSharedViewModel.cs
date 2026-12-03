using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.Shared
{
    public class MotivoChamadosSharedViewModel
    {
        [Display(Name = "Chamado")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? ChamadoId { get; set; }

        [Display(Name = "Motivo")]
        [Required(ErrorMessage = "Informe o {0}.")]
        [StringLength(GlobalVariables.DESCRIPTION, MinimumLength = 10, ErrorMessage = "O {0} deve ter entre {2} e {1} caracteres.")]
        public string? Motivo { get; set; }
    }
}
