using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Define a estrutura base das entidades do sistema.
    /// </summary>
    public abstract class BaseModel
    {
        [Key]
        [Column("iId")]
        public int Id { get; set; }
    }
}
