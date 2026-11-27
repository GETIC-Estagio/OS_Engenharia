using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.Entities
{
    public class LogModel : BaseLogModel
    {
        public string Entidade { get; set; } = null!;
        
        public int? IdEntidade { get; set; }

        public string Origem { get; set; } = null!;

        public string ValorAntigo { get; set; } = null!;

        public string? ValorNovo { get; set; }
    }
}
