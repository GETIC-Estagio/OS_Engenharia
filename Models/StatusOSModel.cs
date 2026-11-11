using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um status possível para uma ordem de serviço.
    /// </summary>
    public class StatusOSModel : BaseModel
    {
        [Column("sNome")]
        public string Nome { get; set; } = null!;

        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();
        public virtual ICollection<HistoricoChamadoModel>? HistoricoChamados { get; set; } = new List<HistoricoChamadoModel>();
    }
}
