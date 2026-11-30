using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Define a estrutura para entidades mais complexas.
    /// </summary>
    public abstract class CRUDModel : BaseLogModel
    {
        public DateTime? DataAtualizacao { get; set; }
        public EnumStatus Status { get; set; } = EnumStatus.Ativo;
    }
}
