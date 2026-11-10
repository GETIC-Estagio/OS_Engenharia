using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um status possível para uma ordem de serviço.
    /// </summary>
    public class StatusOS : BaseModel
    {
        public string Nome { get; set; }
        public virtual ICollection<Chamado>? Chamados { get; set; } = new List<Chamado>();
        public virtual ICollection<HistoricoChamado>? HistoricoChamados { get; set; } = new List<HistoricoChamado>();
    }
}
