using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.DetalhesChamado
{
    /// <summary>
    /// Representa os dados de avaliação de um chamado.
    /// </summary>
    /// <remarks>A quantidade de estrelas deve estar entre 1 e 5.</remarks>
    public class AvaliacaoDetalhesViewModel
    {
        [Required]
        [Range(1, 5)]
        public double Estrelas { get; set; }

        [StringLength(GlobalVariables.COMMENTARY)]
        public string? Comentario { get; set; }
    }
}
