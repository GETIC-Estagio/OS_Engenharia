using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados.ReabrirChamado
{
    public class MotivoChamadoViewModel
    {
        [Required]
        public int ChamadoId { get; set; }

        [Required]
        [StringLength(GlobalVariables.COMMENTARY)]
        public string Motivo { get; set; } = null!;
    }
}
