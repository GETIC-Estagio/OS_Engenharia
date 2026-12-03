using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Controllers.Extensions;
using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Services.Gestor;

namespace OS_Engenharia.Controllers
{
    [Authorize(Roles = nameof(EnumPerfil.Gestor))]
    public class AtribuirChamadosController : Controller
    {
        private readonly IAtribuirChamadosService _chamadoService;

        public AtribuirChamadosController(IAtribuirChamadosService chamadoService)
        {
            _chamadoService = chamadoService;
        }

        //==================================================
        // INDEX
        //==================================================

        [HttpGet]
        public async Task<IActionResult> Index(
            string? busca, int? status = null, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
        {
            itensPorPagina = Math.Clamp(itensPorPagina, 1, 100);
            pagina = Math.Max(pagina, 1);
            busca = busca?.Trim();

            var (linhas, total, paginaAtual) = await _chamadoService
                .ListarChamadoUsuarioAsync(User.GetUsuarioId(), busca, status, pagina, itensPorPagina, ct);

            var model = new ListarMeusChamadosViewModel
            {
                Linhas = linhas,
                Busca = busca,
                Status = status is not null
                ? (EnumStatusChamado)status
                : null,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total
            };

            return View(model);
        }


        //==================================================
        // DISTRIBUTE
        //==================================================

        //==================================================
        // REDISTRIBUTE
        //==================================================

        //==================================================
        // DETAILS
        //==================================================

        //==================================================
        // STATS
        //==================================================

        //==================================================
        // CREATE
        //==================================================
    }
}
