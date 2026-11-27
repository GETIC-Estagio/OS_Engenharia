using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Registra alterações de status e observações associadas a um chamado.
    /// </summary>
    public class HistoricoChamadoModel : BaseLogModel
    {
        public string? Descricao { get; set; }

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
        public int ResponsavelId { get; set; }

        public virtual UsuarioModel Responsavel { get; set; } = null!;
    }
}
