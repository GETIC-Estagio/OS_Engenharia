using OS_Engenharia.Models.ViewModel.Shared;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.ChamadosAtribuidos
{
    /// <summary>
    /// Representa os dados utilizados para atribuir um motivo a chamados.
    /// </summary>
    public class MotivoChamadosAtribuidosViewModel: MotivoChamadosSharedViewModel
    {
        [Required]
        public int Status { get; set; }

        [Required]
        public bool Concluir { get; set; }
    }
}
