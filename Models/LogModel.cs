using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    public class LogModel : BaseLogModel
    {
        [Column("sEntidade")]
        public string Entidade { get; set; } = null!;
        
        [Column("iIdEntidade")]
        public int? IdEntidade { get; set; }

        [Column("sOrigem")]
        public string Origem { get; set; } = null!;

        [Column("sValorAntigo")]
        public string ValorAntigo { get; set; } = null!;

        [Column("sValorNovo")]
        public string? ValorNovo { get; set; }
    }
}
