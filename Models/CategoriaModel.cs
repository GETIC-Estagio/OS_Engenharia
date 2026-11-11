using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa uma categoria de chamados.
    /// </summary>
    public class CategoriaModel : CRUDModel
    {
        [Column("sNome")]
        public string Nome { get; set; } = null!;
        
        /// <summary>
        /// Lista de categorias filha
        /// </summary>
        public virtual ICollection<CategoriaModel>? Categorias { get; set; } = new List<CategoriaModel>();

        [Column("iIdPai")]
        public int? CategoriaPaiId { get; set; }

        public virtual CategoriaModel? CategoriaPai { get; set; }

        /// <summary>
        /// Lista de chamados relacionados a essa categoria
        /// </summary>
        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();
    }
}
