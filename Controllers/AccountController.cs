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
    public class AccountController : Controller
    {
        private readonly DefaultContext _context;

        public AccountController(DefaultContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Login(LoginViewModel model)
        {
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


                return RedirectToAction("Index", "Home");
            }
            else
            {
                return View(model);
            }
        }
    }
}
