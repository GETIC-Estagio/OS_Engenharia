using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Representa um setor da organização.
    /// </summary>
    public class SetorModel : BaseStatusModel
    {
        public string Nome { get; set; } = null!;

        public string Telefone { get; set; } = null!;

        /// <summary>
        /// Lista de usuários vinculados ao setor.
        /// </summary>
        public virtual ICollection<UsuarioModel>? Usuarios { get; set; } = new List<UsuarioModel>();
    }
}
