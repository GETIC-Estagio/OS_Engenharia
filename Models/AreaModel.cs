using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa uma área física da organização onde os chamados podem ser atendidos.
    /// </summary>
    public class AreaModel : CRUDModel
    {
        [Column("iAndar")]
        public EnumAndar Andar { get; set; }

        [Column("sSala")]
        public string Sala { get; set; } = null!;
        
        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();
    }
}
