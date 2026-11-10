using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class UsuarioModel : CRUDModel
    {

        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string SenhaHash { get; set; } = null!;

        public EnumPerfil Perfil { get; set; }

        /// <summary>
        /// Obtém ou define o identificador do setor ao qual o usuário pertence.
        /// </summary>
        public int SetorId { get; set; }

        /// <summary>
        /// Obtém ou define o setor ao qual o usuário pertence.
        /// </summary>
        public virtual SetorModel Setor { get; set; } = null!;

        /// <summary>
        /// Obtém ou define os prazos padrões que o gestor criar.
        /// </summary>
        public virtual ICollection<PrazoPadraoModel>? Prazos { get; set; } = new List<PrazoPadraoModel>();

        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();

        public virtual ICollection<HistoricoChamadoModel>? HistoricoChamados { get; set; } = new List<HistoricoChamadoModel>();
    }
}
