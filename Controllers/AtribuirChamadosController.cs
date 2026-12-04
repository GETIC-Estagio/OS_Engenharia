using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Controllers.Extensions;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Services.Gestor;

namespace OS_Engenharia.Controllers
{
    /// <summary>
    /// Gerencia a atribuição e a redistribuição de chamados.
    /// </summary>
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

        /// <summary>
        /// Lista os chamados conforme os filtros informados e exibe a página correspondente.
        /// </summary>
        /// <remarks>O número da página é limitado ao mínimo de um e a quantidade de itens por página é
        /// limitada entre um e cem.</remarks>
        /// <param name="busca">Texto utilizado para filtrar os chamados.</param>
        /// <param name="categoria">Identificador da categoria utilizada para filtrar os chamados.</param>
        /// <param name="prioridade">Identificador da prioridade utilizada para filtrar os chamados.</param>
        /// <param name="tecnico">Identificador do técnico utilizado para filtrar os chamados.</param>
        /// <param name="dataInicio">Data inicial do período utilizado para filtrar os chamados.</param>
        /// <param name="dataFim">Data final do período utilizado para filtrar os chamados.</param>
        /// <param name="status">Identificador do status utilizado para filtrar os chamados.</param>
        /// <param name="pagina">Número da página a ser exibida.</param>
        /// <param name="itensPorPagina">Quantidade de chamados exibidos por página.</param>
        /// <param name="ct">Token utilizado para observar o cancelamento da operação.</param>
        /// <returns>Uma view contendo a lista paginada de chamados e os filtros aplicados.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(
            string? busca, int? categoria, int? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? dataFim, int? status, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
        {
            itensPorPagina = Math.Clamp(itensPorPagina, 1, 100);
            pagina = Math.Max(pagina, 1);
            busca = busca?.Trim();

            var (linhas, total, paginaAtual) = await _chamadoService
                .ListarTodosChamadosAsync(busca, status, categoria, prioridade,
                tecnico, dataInicio, dataFim, pagina, itensPorPagina, ct);

            var model = new ListarAtribuirChamadosViewModel
            {
                Linhas = linhas,
                Busca = busca,
                Status = status is not null
                ? (EnumStatusChamado)status
                : null,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total,
                Prioridade = prioridade != null
                ? (EnumPrioridade)prioridade
                : null,
                Categoria = categoria,
                Tecnico = tecnico,
                DataInicio = dataInicio,
                DataFim = dataFim
            };

            return View(model);
        }

        //==================================================
        // DISTRIBUTE
        //==================================================

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atribuir(AtribuirChamadoViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                await _chamadoService.AtribuirChamadoAsync(User.GetUsuarioId(), model, ct);
                return RedirectToAction(nameof(Details), new { id = chamadoId });
            }
            catch (RegraInvalidaException ex)
            {
                ModelState.AddModelError(ex.Campo, ex.Message);
                return View(model);
            }
        }

        //==================================================
        // REDISTRIBUTE
        //==================================================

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

            var model = await _chamadoService.DetalhesChamadoAsync((int)id, ct);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }
        //==================================================
        // STATS
        //==================================================

        //==================================================
        // REGISTER
        //==================================================
    }
}
