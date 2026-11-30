using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Representa um usuário do sistema.
    /// </summary>
    public class UsuarioModel : CRUDModel
    {
        public string Nome { get; set; } = null!;

        public string Email { get; set; } = null!;

        public string SenhaHash { get; set; } = null!;

        public EnumPerfil Perfil { get; set; } = EnumPerfil.Solicitante;

        public int? SetorId { get; set; }

        public virtual SetorModel? Setor { get; set; }

        public virtual ICollection<PrazoPadraoModel>? Prazos { get; set; } = new List<PrazoPadraoModel>();

        public virtual ICollection<ChamadoModel>? ChamadosComoSolicitante { get; set; } = new List<ChamadoModel>();

        public virtual ICollection<ChamadoModel>? ChamadosComoTecnico { get; set; } = new List<ChamadoModel>();

        public virtual ICollection<ChamadoModel>? ChamadosComoGestor { get; set; } = new List<ChamadoModel>();

        public virtual ICollection<HistoricoChamadoModel>? HistoricoChamados { get; set; } = new List<HistoricoChamadoModel>();
    }
}
