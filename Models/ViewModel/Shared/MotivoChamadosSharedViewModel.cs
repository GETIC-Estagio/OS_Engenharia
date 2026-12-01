using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.Shared
{
    public class MotivoChamadosSharedViewModel
    {
        [Required]
        public int ChamadoId { get; set; }

        [Required]
        [StringLength(GlobalVariables.COMMENTARY)]
        public string Motivo { get; set; } = null!;
    }
}
