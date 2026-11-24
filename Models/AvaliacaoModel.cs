using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations.Schema;

namespace OS_Engenharia.Models
{
    /// <summary>
    /// Representa a avaliação fornecida para um chamado.
    /// </summary>
    public class AvaliacaoModel : BaseModel
    {
        public double Estrelas { get; set; }

        public string? Comentario { get; set; }

        public int ChamadoId { get; set; }

        public virtual ChamadoModel Chamado { get; set; } = null!;
    }
}
