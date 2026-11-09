using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um setor da organização.
    /// </summary>
    public class Setor : CRUDModel
    {
        public string Nome { get; set; } = null!;

        public string Telefone { get; set; } = null!;

        /// <summary>
        /// Obtém ou define os usuários vinculados ao setor.
        /// </summary>
        public virtual ICollection<Usuario>? Usuarios { get; set; } = new List<Usuario>();
    }
}
