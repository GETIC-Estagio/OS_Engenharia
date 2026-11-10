using OS_Engenharia.Enums;

namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Define propriedades comuns de criação, atualização e status para entidades mais complexas.
    /// </summary>
    public abstract class CRUDModel : BaseModel
    {
        public DateTime DataCriacao { get; set; }

        public DateTime DataAtualizacao { get; set; }

        public EnumStatus Status { get; set; }
    }
}
