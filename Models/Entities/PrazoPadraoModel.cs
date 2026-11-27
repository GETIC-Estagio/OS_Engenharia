using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Representa um prazo padrão definido por um usuário gestor.
    /// </summary>
    public class PrazoPadraoModel : BaseModel
    {
        public string Nome { get; set; } = null!;

        public int Dias { get; set; }

        public int GestorId { get; set; }
        
        public virtual UsuarioModel Usuario { get; set; } = null!;
    }
}
