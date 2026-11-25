namespace OS_Engenharia.Models.ViewModel.MeusChamados.DetalhesChamado
{
    /// <summary>
    /// Representa os detalhes de um registro no histórico de um chamado.
    /// </summary>
    public class HistoricoChamadoDetalhesViewModel
    {
        public string Status { get; set; } = null!;
        public DateTime Data { get; set; }
        public string Responsavel { get; set; } = null!;
        public string? Descricao { get; set; }
    }
}
