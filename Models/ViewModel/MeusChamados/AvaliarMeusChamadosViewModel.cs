using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    public class AvaliarMeusChamadosViewModel
    {
        [Display(Name = "Estrelas")]
        [Required(ErrorMessage = "Informe a quantidade de {0}.")]
        [Range(1, 5, ErrorMessage = "A quantidade de {0} deve ser entre {1} e {2}.")]
        public int? Estrelas { get; set; }

        [Display(Name = "Comentário")]
        [StringLength(GlobalVariables.COMMENTARY, ErrorMessage = "O {0} deve ter no máximo {1} caracteres.")]
        public string? Comentario { get; set; }

        [Display(Name = "Chamado")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? ChamadoId { get; set; }
    }
}
