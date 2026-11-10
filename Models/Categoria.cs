using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa uma categoria de chamados.
    /// </summary>
    public class Categoria : CRUDModel
    {
        public string Nome { get; set; } = null!;
        
        /// <summary>
        /// Lista de categorias filha
        /// </summary>
        public virtual ICollection<Categoria>? Categorias { get; set; } = new List<Categoria>();

        public int? CategoriaPaiId { get; set; }

        public virtual Categoria? CategoriaPai { get; set; }

        /// <summary>
        /// Lista de chamados relacionados a essa categoria
        /// </summary>
        public virtual ICollection<Chamado>? Chamados { get; set; } = new List<Chamado>();
    }
}
