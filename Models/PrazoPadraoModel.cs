using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um prazo padrão definido por um usuário gestor.
    /// </summary>
    public class PrazoPadraoModel : BaseModel
    {
        [Column("sNome")]
        public string Nome { get; set; } = null!;

        [Column("iDias")]
        public int Dias { get; set; }

        [Column("iIdGestor")]
        public int GestorId { get; set; }
        
        public virtual UsuarioModel Usuario { get; set; } = null!;
    }
}
