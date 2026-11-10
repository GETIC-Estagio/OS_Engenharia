
using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Registra alterações de status e observações associadas a um chamado.
    /// </summary>
    public class HistoricoChamadoModel : BaseModel
    {
        public DateTime DataHoraStatus { get; set; } = DateTime.Now;
        public string? Observacao { get; set; }

        // ======================================
        // Chamado
        // ======================================
        public int ChamadoId { get; set; }

        public virtual ChamadoModel Chamado { get; set; } = null!;


        // ======================================
        // StatusOS
        // ======================================
        public int StatusOSId { get; set; }

        public virtual StatusOSModel StatusOS { get; set; } = null!;


        // ======================================
        // Usuario
        // ======================================
        public int UsuarioId { get; set; }

        public virtual UsuarioModel Usuario { get; set; } = null!;
    }
}
