using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Services.MeusChamados;
using OS_Engenharia.Services.Tecnico;
using System.Security.Claims;

namespace OS_Engenharia.Controllers
{
    [Authorize(Roles = nameof(EnumPerfil.Tecnico))]
    public class ChamadosAtribuidosController : Controller
    {
        private readonly IChamadosAtribuidosService _chamadoService;

        public ChamadosAtribuidosController(IChamadosAtribuidosService chamadoService)
        {
            _chamadoService = chamadoService;
        }


        //==================================================
        // ATTRIBUTIONS 
        //==================================================
        //[HttpGet]
        //public async Task<IActionResult> Index(
        //    string? busca, int status = 0, int categoria = 0, int prioridade = 0, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
        //{
        //    if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
        //        return Challenge();

        //    itensPorPagina = Math.Clamp(itensPorPagina, 1, 100);
        //    pagina = Math.Max(pagina, 1);
        //    busca = busca?.Trim();

        //    var (linhas, total, paginaAtual) = await _chamadoService
        //        .ListarChamadoUsuarioAsync(usuarioId, busca, status, pagina, itensPorPagina, ct);

        //    var model = new MeusChamadosDetalhesViewModel
        //    {
        //        Linhas = linhas,
        //        Busca = busca,
        //        Status = status,
        //        PaginaAtual = paginaAtual,
        //        ItensPorPagina = itensPorPagina,
        //        TotalItens = total
        //    };

        //    return View(model);
        //}



        //==================================================
        // UPDATE
        //==================================================
    }
}
