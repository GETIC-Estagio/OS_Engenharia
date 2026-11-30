using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.Account;
using System.Security.Claims;

namespace OS_Engenharia.Controllers
{
    /// <summary>
    /// Provem autenticação de usuário, gerenciamento de sessão, e ações de controle de acesso.
    /// </summary>
    public class AccountController : Controller
    {
        private readonly DefaultContext _context;

        public AccountController(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Mostra a view de login.
        /// </summary>
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        /// <summary>
        /// Autentica um usuario com as credenciais de login.
        /// </summary>
        /// <remarks>Precisa de um token válido e rejeita senhas e emails inválidos.</remarks>
        /// <param name="model">As credenciais de login informadas pelo usuário.</param>
        /// <returns>Redireciona para o Index de cada perfil; se não, a view de login.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
            if (User.Identity?.IsAuthenticated == true) return RedirectToAction("Index", "MeusChamados");

            if (ModelState.IsValid)
            {
                var usuario = await _context.Usuarios.FirstOrDefaultAsync(u => u.Email == model.Email);
                var hasher = new PasswordHasher<UsuarioModel>();

                var verificarSenha = usuario != null &&
                    hasher.VerifyHashedPassword(usuario, usuario.SenhaHash, model.Senha) != PasswordVerificationResult.Failed;

                if (!verificarSenha)
                {
                    ModelState.AddModelError(string.Empty, "Email ou senha incorretos");
                    return View(model);
                }

                var claims = new List<Claim>();

                claims.Add(new Claim(ClaimTypes.NameIdentifier, usuario!.Id.ToString()));
                claims.Add(new Claim(ClaimTypes.Name, usuario.Nome));
                claims.Add(new Claim(ClaimTypes.Role, usuario.Perfil.ToString()));


                var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                var principal = new ClaimsPrincipal(identity);

                await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, principal);

                return RedirectToAction("Index", "MeusChamados");
            }
            else
            {
                return View(model);
            }
        }

        /// <summary>
        /// Desloga o usuário e termina a sessão.
        /// </summary>
        /// <returns>Volta para a tela de login.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToAction(nameof(Login));
        }

        /// <summary>
        /// Retorna a view de acesso-negado.
        /// </summary>
        /// <returns>A view renderizada para a página de acesso negado</returns>
        public IActionResult AccessDenied() => View();
    }
}
