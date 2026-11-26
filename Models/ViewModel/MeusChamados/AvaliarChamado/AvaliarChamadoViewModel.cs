using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados.AvaliarChamado
{
    public class AvaliarChamadoViewModel
    {
        [Required]
        [Range(1, 5)]
        public int Estrelas { get; set; }

        [StringLength(GlobalVariables.COMMENTARY)]
        public string? Comentario { get; set; }

        [Required]
        public int ChamadoId { get; set; }
    }
}
