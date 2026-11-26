using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.Account
{
    public class LoginViewModel
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = null!;
    }
}
