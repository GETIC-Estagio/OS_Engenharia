using OS_Engenharia.Enums;
using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Representa um chamado de serviço e seus dados, responsáveis e relações associadas.
    /// </summary>
    public class ChamadoModel : CRUDModel
    {
        public string Descricao { get; set; } = null!;

        public string Protocolo { get; set; } = null!;

        public DateTime? Prazo { get; set; }

        public int Andar { get; set; }

        public string Sala { get; set; } = null!;

        public EnumPrioridade Prioridade { get; set; }

        public DateTime? DataConclusao { get; set; }

        public bool Confirmado { get; set; }

        // ======================================
        // Solicitante
        // ======================================
        public int SolicitanteId { get; set; }

        public virtual UsuarioModel Solicitante { get; set; } = null!;

        // ======================================
        // Tecnico
        // ======================================
        public int? TecnicoId { get; set; }

        public virtual UsuarioModel? Tecnico { get; set; } = null!;

        // ======================================
        // Gestor
        // ======================================
        public int? GestorId { get; set; }

        public virtual UsuarioModel? Gestor { get; set; } = null!;

        // ======================================
        // Categoria
        // ======================================
        public int CategoriaId { get; set; }

        public virtual CategoriaModel Categoria { get; set; } = null!;

        // ======================================
        // StatusOS
        // ======================================
        public int StatusOSId { get; set; } = (int)EnumStatusChamado.Aberto;

        public virtual StatusOSModel StatusOS { get; set; } = null!;

        // ======================================
        // Avaliacao
        // ======================================
        public virtual AvaliacaoModel? Avaliacao { get; set; }

        // ======================================
        // HistoricoChamado
        // ======================================
        public virtual ICollection<HistoricoChamadoModel> Historico { get; set; } = new List<HistoricoChamadoModel>();
    }
}
