using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    public class AbrirMeusChamadosViewModel
    {
        [Required]
        public int CategoriaId { get; set; }

        [Required]
        [Range(0, 3)]
        public int Andar { get; set; }

        [Required]
        [StringLength(GlobalVariables.ROOM)]
        public string Sala { get; set; } = null!;

        [Required]
        [StringLength(GlobalVariables.DESCRIPTION)]
        public string Descricao { get; set; } = null!;
    }
}
