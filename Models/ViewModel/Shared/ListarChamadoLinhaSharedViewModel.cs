namespace OS_Engenharia.Models.ViewModel.Shared
{
    /// <summary>
    /// Representa os dados resumidos de uma linha de chamado.
    /// </summary>
    public abstract class ListarChamadoLinhaSharedViewModel
    {
        public int Id { get; set; }
        public string Protocolo { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string Local { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime? Prazo { get; set; }
    }
}
