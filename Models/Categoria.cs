using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    public class Categoria : CRUDModel
    {
        public string Nome { get; set; } = null!;
        
        /// <summary>
        /// Obtém ou define as categorias filhas.
        /// </summary>
        public virtual ICollection<Categoria>? Categorias { get; set; } = new List<Categoria>();

        /// <summary>
        /// Obtém ou define o identificador da categoria pai, se houver.
        /// </summary>
        public int? CategoriaPaiId { get; set; }

        /// <summary>
        /// Obtém ou define a Categoria Pai, se houver.
        /// </summary>
        public virtual Categoria? CategoriaPai { get; set; }

    }
}
