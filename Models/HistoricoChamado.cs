
using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Registra alterações de status e observações associadas a um chamado.
    /// </summary>
    public class HistoricoChamado : BaseModel
    {
        public DateTime DataHoraStatus { get; set; } = DateTime.Now;
        public string? Observacao { get; set; }

        // ======================================
        // Chamado
        // ======================================
        public int ChamadoId { get; set; }

        public virtual Chamado Chamado { get; set; } = null!;


        // ======================================
        // StatusOS
        // ======================================
        public int StatusOSId { get; set; }

        public virtual StatusOS StatusOS { get; set; } = null!;


        // ======================================
        // Usuario
        // ======================================
        public int UsuarioId { get; set; }

        public virtual Usuario Usuario { get; set; } = null!;
    }
}
