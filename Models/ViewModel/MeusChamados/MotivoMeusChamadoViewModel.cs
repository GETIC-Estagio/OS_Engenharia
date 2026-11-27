using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    public class MotivoMeusChamadoViewModel
    {
        [Required]
        public int ChamadoId { get; set; }

        [Required]
        [StringLength(GlobalVariables.COMMENTARY)]
        public string Motivo { get; set; } = null!;
    }
}
