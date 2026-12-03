using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Enums;

namespace OS_Engenharia.Controllers
{
    [Authorize(Roles = nameof(EnumPerfil.Gestor))]
    public class AtribuirChamadosController : Controller
    {
    }
}
