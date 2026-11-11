using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um setor da organização.
    /// </summary>
    public class SetorModel : CRUDModel
    {
        [Column("sNome")]
        public string Nome { get; set; } = null!;

        [Column("sTelefone")]
        public string Telefone { get; set; } = null!;

        /// <summary>
        /// Lista de usuários vinculados ao setor.
        /// </summary>
        public virtual ICollection<UsuarioModel>? Usuarios { get; set; } = new List<UsuarioModel>();
    }
}
