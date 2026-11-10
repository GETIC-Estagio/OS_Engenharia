using OS_Engenharia.Models.BaseModels;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa a avaliação fornecida para um chamado.
    /// </summary>
    public class Avaliacao : BaseModel
    {
        public int Estrelas { get; set; }
        public string Comentario { get; set; }
        public int ChamadoId { get; set; }
        public virtual Chamado Chamado { get; set; } = null!;
    }
}
