using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    public class AbrirMeusChamadosViewModel
    {
        [Display(Name = "Categoria")]
        [Required(ErrorMessage = "Selecione uma {0}.")]
        public int? CategoriaId { get; set; }

        [Display(Name = "Andar")]
        [Required(ErrorMessage = "Selecione o {0}.")]
        [EnumDataType(typeof(EnumAndar))]
        public EnumAndar? Andar { get; set; }

        [Display(Name = "Sala")]
        [Required(ErrorMessage = "Informe a {0}.")]
        [StringLength(GlobalVariables.ROOM, ErrorMessage = "A {0} deve ter no máximo {1} caracteres.")]
        public string? Sala { get; set; }

        [Display(Name = "Descrição")]
        [Required(ErrorMessage = "Informe a {0}.")]
        [StringLength(GlobalVariables.DESCRIPTION, MinimumLength = 20, ErrorMessage = "A {0} deve ter entre {2} e {1} caracteres.")]
        public string? Descricao { get; set; }
    }
}