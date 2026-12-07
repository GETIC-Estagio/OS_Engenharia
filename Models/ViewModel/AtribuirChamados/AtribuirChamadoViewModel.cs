using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.AtribuirChamados
{
    /// <summary>
    /// Representa os dados necessários para atribuir um chamado a um técnico.
    /// </summary>
    public class AtribuirChamadoViewModel  : IValidatableObject
    {
        [Display(Name = "Chamado")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? ChamadoId { get; set; }

        [Display(Name = "Tecnico")]
        [Required(ErrorMessage = "{0} não informado.")]
        public int? Tecnico { get; set; }

        [Display(Name = "Prioridade")]
        [Required(ErrorMessage = "{0} não informado.")]
        [EnumDataType(typeof(EnumPrioridade))]
        public EnumPrioridade? Prioridade { get; set; }

        [Display(Name = "PrazoPadrao")]
        //id do prazo padrão no banco
        public int? PrazoPadrao { get; set; }

        [Display(Name = "Prazo")]
        public DateTime? Prazo { get; set; }

        [Display(Name = "Motivo")]
        [StringLength(GlobalVariables.COMMENTARY, ErrorMessage = "O {0} deve ter no máximo {1} caracteres.")]
        [Required(ErrorMessage = "{0} não informado.")]
        public string Motivo { get; set; } = null!;

        public IEnumerable<ValidationResult> Validate(ValidationContext context)
        {
            if (PrazoPadrao is null && Prazo is null)
                yield return new ValidationResult("Informe um prazo para o chamado.");

            if (PrazoPadrao is not null && Prazo is not null)
                yield return new ValidationResult("Escolha um prazo para ser utilizado.");
        }
    }
}
