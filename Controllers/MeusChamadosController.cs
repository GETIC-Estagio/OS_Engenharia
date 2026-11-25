using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.MeusChamados.AbrirChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.DetalhesChamado;
using OS_Engenharia.Services;
using System.Security.Claims;

namespace OS_Engenharia.Controllers
{
    [Authorize(Roles = nameof(EnumPerfil.Solicitante) + "," + nameof(EnumPerfil.Tecnico)
         + "," + nameof(EnumPerfil.Gestor))]
    public class MeusChamadosController : Controller
    {
        private readonly IChamadoService _chamadoService;

        public MeusChamadosController(IChamadoService chamadoService)
        {
            _chamadoService = chamadoService;
        }

        //==================================================
        // INDEX
        //==================================================

        /// <summary>
        /// Exibe os chamados associados ao usuário autenticado.
        /// </summary>
        /// <param name="busca">Texto usado para filtrar os chamados.</param>
        /// <param name="status">Status usado para filtrar os chamados.</param>
        /// <param name="pagina">Número da página solicitada.</param>
        /// <param name="itensPorPagina">Quantidade de chamados exibidos por página.</param>
        /// <param name="ct">Token usado para cancelar a operação.</param>
        /// <returns>Uma resposta que exibe os chamados do usuário ou solicita autenticação.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(
        string? busca, int status = 0, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            itensPorPagina = Math.Clamp(itensPorPagina, 1, 100);
            pagina = Math.Max(pagina, 1);
            busca = busca?.Trim();

            var (linhas, total, paginaAtual) = await _chamadoService
                .ListarChamadoUsuarioAsync(usuarioId, busca, status, pagina, itensPorPagina, ct);

            var model = new MeusChamadosViewModel
            {
                Linhas = linhas,
                Busca = busca,
                Status = status,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total
            };

            return View(model);
        }

        //==================================================
        // CREATE
        //==================================================

        /// <summary>
        /// Abre a página para cadastrar um novo chamado.
        /// </summary>
        /// <returns>A view que contém um novo modelo de chamado.</returns>
        [HttpGet]
        public IActionResult Create() => View(new AbrirChamadoViewModel());

        /// <summary>
        /// Abre um chamado para o usuário autenticado.
        /// </summary>
        /// <param name="model">Os dados utilizados para abrir o chamado.</param>
        /// <param name="ct">Token usado para observar o cancelamento da operação.</param>
        /// <returns>Redireciona para os detalhes do chamado criado, exibe o modelo quando os dados são inválidos ou retorna um
        /// desafio quando o usuário não pode ser identificado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AbrirChamadoViewModel model, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var chamadoId = await _chamadoService.AbrirChamadoAsync(usuarioId, model, ct);
                return RedirectToAction(nameof(Details), new { id = chamadoId });
            }
            catch (RegraInvalidaException ex)
            {
                ModelState.AddModelError(ex.Campo, ex.Message);
                return View(model);
            }
        }

        //==================================================
        // DETAILS
        //==================================================
        
        /// <summary>
        /// Exibe os detalhes de um chamado pertencente ao usuário autenticado.
        /// </summary>
        /// <param name="id">Identificador do chamado.</param>
        /// <param name="ct">Token usado para observar o cancelamento da operação.</param>
        /// <returns>A view com os detalhes do chamado, ou um resultado de erro quando o chamado não existe ou o usuário não está
        /// autenticado.</returns>
        [HttpGet]
        public async Task<IActionResult> Details(int? id, CancellationToken ct = default)
        {
            if (id == null)
            {
                return NotFound();
            }

            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            var model = await _chamadoService.DetalhesChamadoAsync((int)id, usuarioId, ct);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }


    }
}
