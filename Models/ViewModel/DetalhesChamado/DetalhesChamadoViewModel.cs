using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.DetalhesChamado
{
    /// <summary>
    /// Representa os detalhes completos de um chamado.
    /// </summary>
    public class DetalhesChamadoViewModel
    {
        public string Protocolo { get; set; } = null!;
        public string Status { get; set; } = null!;
        public string? Prioridade { get; set; }
        public DateTime Prazo { get; set; }

        //Verifica o chamado foi concluido dentro do prazo dado
        public bool DentroPrazo { get; set; } = true;

        // Se não foi, quantos dias se passaram desde o esperado
        public int QuantosDiasAposPrazo =>
            DentroPrazo == false
            ? (ConcluidoEm - Prazo).Days
            : 0;

        public string Solicitante { get; set; } = null!;
        public string? Tecnico { get; set; }
        public string? Gestor { get; set; }
        public DateTime AbertoEm { get; set; }
        public DateTime ConcluidoEm { get; set; }
        public string Descricao { get; set; } = null!;
        public List<HistoricoChamadoDetalhesViewModel> Historico { get; set; } = new();
        public AvaliacaoDetalhesViewModel? Avaliacao { get; set; }
    }
}
