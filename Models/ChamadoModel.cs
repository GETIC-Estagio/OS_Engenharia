using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa um chamado de serviço e seus dados, responsáveis e relações associadas.
    /// </summary>
    public class ChamadoModel : CRUDModel
    {
        public string Descricao { get; set; }
        public string Protocolo { get; set; }
        public DateTime Prazo { get; set; }
        public DateTime DataConclusao { get; set; }


        // ======================================
        // Solicitante
        // ======================================
        public int SolicitanteId { get; set; }

        public virtual UsuarioModel Solicitante { get; set; } = null!;


        // ======================================
        // Tecnico
        // ======================================
        public int TecnicoId { get; set; }

        public virtual UsuarioModel Tecnico { get; set; } = null!;


        // ======================================
        // Gestor
        // ======================================
        public int GestorId { get; set; }

        public virtual UsuarioModel Gestor { get; set; } = null!;


        // ======================================
        // Area
        // ======================================
        public int AreaId { get; set; }

        public virtual AreaModel Area { get; set; } = null!;


        // ======================================
        // Categoria
        // ======================================
        public int CategoriaId { get; set; }

        public virtual CategoriaModel Categoria { get; set; } = null!;


        // ======================================
        // StatusOS
        // ======================================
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
