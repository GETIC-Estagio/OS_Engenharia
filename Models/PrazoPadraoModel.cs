using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um prazo padrão definido por um usuário gestor.
    /// </summary>
    public class PrazoPadraoModel : BaseModel
    {
        public string Nome { get; set; }
        public int Dias { get; set; }
        public int UsuarioId { get; set; }
        public virtual UsuarioModel Usuario { get; set; } = null!;
    }
}
