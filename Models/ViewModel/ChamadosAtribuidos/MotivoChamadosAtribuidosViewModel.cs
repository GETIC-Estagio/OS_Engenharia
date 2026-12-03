using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.Shared;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.ChamadosAtribuidos
{
    /// <summary>
    /// Representa os dados utilizados para atribuir um motivo a chamados.
    /// </summary>
    public class MotivoChamadosAtribuidosViewModel: IValidatableObject
    {
        [Display(Name = "Chamado")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? ChamadoId { get; set; }

        [Display(Name = "Motivo")]
        [StringLength(GlobalVariables.DESCRIPTION, ErrorMessage = "O {0} deve ter no máximo {1} caracteres.")]
        public string? Motivo { get; set; }

        [Display(Name = "Status")]
        [Required(ErrorMessage = "Selecione um {0}.")]
        [EnumDataType(typeof(EnumStatusChamado), ErrorMessage = "{0} inválido.")]
        public EnumStatusChamado? Status { get; set; }

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (Status == EnumStatusChamado.Concluido && string.IsNullOrWhiteSpace(Motivo))
                yield return new ValidationResult("Informe o motivo para concluir.", [nameof(Motivo)]);
        }
    }
}