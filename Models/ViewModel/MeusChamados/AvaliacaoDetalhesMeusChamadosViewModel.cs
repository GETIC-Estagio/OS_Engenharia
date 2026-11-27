using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    /// <summary>
    /// Representa os dados de avaliação de um chamado.
    /// </summary>
    /// <remarks>A quantidade de estrelas deve estar entre 1 e 5.</remarks>
    public class AvaliacaoDetalhesMeusChamadosViewModel
    {
        public int Estrelas { get; set; }
        public string? Comentario { get; set; }
    }
}
