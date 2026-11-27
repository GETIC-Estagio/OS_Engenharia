using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    /// <summary>
    /// Representa os detalhes completos de um chamado.
    /// </summary>
    public class DetalhesChamadoViewModel
    {
        public int Id { get; set; }
        public string Protocolo { get; set; } = null!;
        public string Status { get; set; } = null!;
        public EnumPrioridade? Prioridade { get; set; }
        public DateTime? Prazo { get; set; }

        //Verifica o chamado foi concluido dentro do prazo dado
        public bool DentroPrazo =>
            ConcluidoEm is null || Prazo is null
            || ConcluidoEm.Value.Date <= Prazo.Value.Date;

        // Se não foi, quantos dias se passaram desde o esperado
        public int QuantosDiasAposPrazo =>
            ConcluidoEm is { } concluido && Prazo is { } prazo 
            && concluido.Date > prazo.Date
            ? (concluido.Date - prazo.Date).Days
            : 0;

        public string Solicitante { get; set; } = null!;
        public string? Tecnico { get; set; }
        public string? Gestor { get; set; }
        public DateTime AbertoEm { get; set; }
        public DateTime? ConcluidoEm { get; set; }

        //Reservado para mostrar opções de confirmação de chamado concluído 
        public bool Concluido =>
            ConcluidoEm != null;

        public string Descricao { get; set; } = null!;
        public List<HistoricoMeusChamadosDetalhesViewModel> Historico { get; set; } = new();
        public AvaliacaoDetalhesMeusChamadosViewModel? Avaliacao { get; set; } = null!;

        public bool PodeAvaliar =>
            Avaliacao != null && Avaliacao.Estrelas >= 5 && ConcluidoEm != null;

        public string Categoria { get; set; } = null!;
        public int Andar { get; set; }
        public string Sala { get; set; } = null!;
    }
}
