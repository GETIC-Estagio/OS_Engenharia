using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.Account
{
    /// <summary>
    /// Representa os dados necessários para autenticar um usuário.
    /// </summary>
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Informe o email")]
        [EmailAddress(ErrorMessage = "Email inválido")]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Informe a senha")]
        [DataType(DataType.Password)]
        public string Senha { get; set; } = null!;
    }
}
