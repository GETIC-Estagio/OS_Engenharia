using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Representa uma categoria de chamados.
    /// </summary>
    public class CategoriaModel : BaseStatusModel
    {
        public string Nome { get; set; } = null!;
        
        /// <summary>
        /// Lista de categorias filha
        /// </summary>
        public virtual ICollection<CategoriaModel>? Subcategorias { get; set; } = new List<CategoriaModel>();

        public int? CategoriaPaiId { get; set; }

        public virtual CategoriaModel? CategoriaPai { get; set; }

        /// <summary>
        /// Lista de chamados relacionados a essa categoria
        /// </summary>
        public virtual ICollection<ChamadoModel>? Chamados { get; set; } = new List<ChamadoModel>();

        public bool PermiteTerceiros { get; set; }
    }
}
