using OS_Engenharia.Enums;

namespace OS_Engenharia.Models.ViewModel.Shared
{
    /// <summary>
    /// Representa os dados de uma linha de chamado.
    /// </summary>
    public abstract class ListarChamadoLinhaSharedViewModel
    {
        public int Id { get; set; }
        public string Protocolo { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        
        public EnumAndar Andar { get; set; }
        public string Sala { get; set; } = null!;

        public string Local => $"{nameof(Andar)} · {Sala}";

        public EnumStatusChamado Status { get; set; }
        public DateTime? Prazo { get; set; }
    }
}
