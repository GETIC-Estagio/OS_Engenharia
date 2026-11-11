using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class UsuarioModel : CRUDModel
    {
        [Column("sNome")]
        public string Nome { get; set; } = null!;

        [Column("sEmail")]
        public string Email { get; set; } = null!;

        [Column("sHashSenha")]
        public string SenhaHash { get; set; } = null!;

        [Column("iPerfil")]
        public EnumPerfil Perfil { get; set; }

        [Column("iIdSetor")]
        public int SetorId { get; set; }

        public virtual SetorModel Setor { get; set; } = null!;

        public virtual ICollection<PrazoPadraoModel>? Prazos { get; set; } = new List<PrazoPadraoModel>();

        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();

        public virtual ICollection<HistoricoChamadoModel>? HistoricoChamados { get; set; } = new List<HistoricoChamadoModel>();
    }
}
