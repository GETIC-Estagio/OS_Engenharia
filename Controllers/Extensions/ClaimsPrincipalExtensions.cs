using System.Security.Claims;

namespace OS_Engenharia.Controllers.Extensions
{
    public static class ClaimsPrincipalExtensions
    {
        public static int GetUsuarioId(this ClaimsPrincipal user)
        {
            if (int.TryParse(user.FindFirstValue(ClaimTypes.NameIdentifier), out var id))
                return id;

            throw new InvalidOperationException("Usuário autenticado sem o claim de Id.");
        }
    }
}
