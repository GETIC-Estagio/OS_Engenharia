
using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Registra alterações de status e observações associadas a um chamado.
    /// </summary>
    public class HistoricoChamadoModel : BaseLogModel
    {
        [Column("sObservacao")]
        public string? Observacao { get; set; }

        // ======================================
        // Chamado
        // ======================================
        [Column("iIdChamado")]
        public int ChamadoId { get; set; }

        public virtual ChamadoModel Chamado { get; set; } = null!;


        // ======================================
        // StatusOS
        // ======================================
        [Column("iIdStatusChamado")]
        public int StatusOSId { get; set; }

        public virtual StatusOSModel StatusOS { get; set; } = null!;


        // ======================================
        // Usuario
        // ======================================
        [Column("iIdResponsavelStatus")]
        public int ResponsavelId { get; set; }

        public virtual UsuarioModel Responsavel { get; set; } = null!;
    }
}
