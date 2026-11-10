using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class Usuario : CRUDModel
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
        public virtual Setor Setor { get; set; } = null!;

        /// <summary>
        /// Obtém ou define os prazos padrões que o gestor criar.
        /// </summary>
        public virtual ICollection<PrazoPadrao>? Prazos { get; set; } = new List<PrazoPadrao>();

        public virtual ICollection<Chamado>? Chamados { get; set; } = new List<Chamado>();

        public virtual ICollection<HistoricoChamado>? HistoricoChamados { get; set; } = new List<HistoricoChamado>();
    }
}
