namespace OS_Engenharia.Models.ViewModel.Shared
{
    /// <summary>
    /// Representa os dados de avaliação de um chamado.
    /// </summary>
    /// <remarks>A quantidade de estrelas deve estar entre 1 e 5.</remarks>
    public class AvaliacaoChamadosSharedViewModel
    {
        public int Estrelas { get; set; }
        public string? Comentario { get; set; }
    }
}
