using OS_Engenharia.Models.BaseModels;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados.IndexChamado
{
    /// <summary>
    /// Representa uma linha resumida de um chamado.
    /// </summary>
    public class ChamadoLinhaViewModel
    {
        public int Id { get; set; }
        public string Protocolo { get; set; } = null!;
        public string Categoria { get; set; } = null!;
        public string Local { get; set; } = null!;
        public string Status { get; set; } = null!;
        public DateTime? Prazo { get; set; }
        public DateTime? Atualizacao { get; set; }
        public bool Confirmar { get; set; }
    }
}
