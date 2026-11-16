using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Define propriedades comuns de criação, atualização e status para entidades mais complexas.
    /// </summary>
    public abstract class CRUDModel : BaseLogModel
    {
        [Column("dtDataAtualizacao")]
        public DateTime? DataAtualizacao { get; set; }

        [Column("iStatus")]
        public EnumStatus Status { get; set; }
    }
}
