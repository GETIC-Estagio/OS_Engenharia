using OS_Engenharia.Enums;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa uma área física da organização onde os chamados podem ser atendidos.
    /// </summary>
    public class Area : CRUDModel
    {
        public EnumAndar Andar { get; set; }
        public string Sala { get; set; }
        public virtual ICollection<Chamado>? Chamados { get; set; } = new List<Chamado>();
    }
}
