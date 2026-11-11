using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um chamado de serviço e seus dados, responsáveis e relações associadas.
    /// </summary>
    public class ChamadoModel : CRUDModel
    {
        [Column("sDescricao")]
        public string Descricao { get; set; } = null!;

        [Column("sProtocolo")]
        public string Protocolo { get; set; } = null!;

        [Column("dtPrazo")]
        public DateTime Prazo { get; set; }

        [Column("dtDataConclusao")]
        public DateTime DataConclusao { get; set; }


        // ======================================
        // Solicitante
        // ======================================
        [Column("iIdSolicitante")]
        public int SolicitanteId { get; set; }

        public virtual UsuarioModel Solicitante { get; set; } = null!;


        // ======================================
        // Tecnico
        // ======================================
        [Column("iIdTecnico")]
        public int TecnicoId { get; set; }

        public virtual UsuarioModel Tecnico { get; set; } = null!;


        // ======================================
        // Gestor
        // ======================================
        [Column("iIdGestor")]
        public int GestorId { get; set; }

        public virtual UsuarioModel Gestor { get; set; } = null!;


        // ======================================
        // Area
        // ======================================
        [Column("iIdArea")]
        public int AreaId { get; set; }

        public virtual AreaModel Area { get; set; } = null!;


        // ======================================
        // Categoria
        // ======================================
        [Column("iIdCategoria")]
        public int CategoriaId { get; set; }

        public virtual CategoriaModel Categoria { get; set; } = null!;


        // ======================================
        // StatusOS
        // ======================================
        [Column("iIdStatusChamado")]
        public int StatusOSId { get; set; }

        public virtual StatusOSModel StatusOS { get; set; } = null!;


        // ======================================
        // Avaliacao
        // ======================================
        public virtual AvaliacaoModel? Avaliacao { get; set; }


        // ======================================
        // HistoricoChamado
        // ======================================
        public virtual HistoricoChamadoModel? HistoricoChamado { get; set; }
    }
}
