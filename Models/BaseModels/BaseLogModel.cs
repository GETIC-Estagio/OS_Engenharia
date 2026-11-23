using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Define a estrutura base das entidades de log do sistema
    /// </summary>
    public class BaseLogModel : BaseModel
    {
        public DateTime DataCriacao { get; set; } = DateTime.Now; 
    }
}
