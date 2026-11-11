using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.BaseModels
{
    public class BaseLogModel : BaseModel
    {
        [Column("dtDataCriacao")]
        public DateTime DataCriacao { get; set; } = DateTime.Now; 
    }
}
