using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Controllers.Extensions;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Services.Gestor;

namespace OS_Engenharia.Controllers
{
    /// <summary>
    /// Controlador responsavel pelo gerenciamento de chamados.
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
        // LISTAR CHAMADOS
        //==================================================

        /// <summary>
        /// Lista os chamados conforme os filtros informados e exibe a página correspondente.
        /// </summary>
        /// <returns>Uma view contendo a lista paginada de chamados e os filtros aplicados.</returns>
        [HttpGet]
        public async Task<IActionResult> ListarTodosChamados(
            string? busca, int? categoria, EnumPrioridade? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? dataFim, EnumStatusChamado? status, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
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
                Status = status,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total,
                Prioridade = prioridade,
                Categoria = categoria,
                Tecnico = tecnico,
                DataInicio = dataInicio,
                DataFim = dataFim
            };

            return View(model);
        }

        //==================================================
        // ATRIBUIR E REATRIBUIR
        //==================================================

        /// <summary>
        /// Carrega a tela de atribuição ou reatribuição de um chamado.
        /// </summary>
        /// <returns>A view de atribuição com os dados do chamado; NotFound quando o identificador é inválido ou o chamado não
        /// pode ser carregado.</returns>
        [HttpGet]
        public async Task<IActionResult> AtribuirChamado(int? id, CancellationToken ct = default) //id do chamado
        {
            if (id is null)
                return NotFound();

            var model = new AtribuirChamadosPaginasViewModel { ChamadoId = id };

            if (!await _chamadoService.CarregarTelaAtribuicaoAsync(model, User.GetUsuarioId(), preencherValores: true, ct))
                return NotFound();

            return View(model);
        }

        /// <summary>
        /// Atribui ou reatribui ao chamado os dados informados no modelo.
        /// </summary>
        /// <returns>Redireciona para a listagem de chamados ou exibe a tela com os erros de validação.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtribuirChamados(AtribuirChamadoViewModel model, CancellationToken ct = default)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    await _chamadoService.AtribuirChamadosAsync(User.GetUsuarioId(), model, ct);
                    TempData["Sucesso"] = "Chamado atribuído";
                    return RedirectToAction(nameof(AtribuirChamado));
                }
                catch (RegraInvalidaException ex)
                {
                    ModelState.AddModelError(ex.Campo, ex.Message);
                }
            }

            if (!await _chamadoService.CarregarTelaAtribuicaoAsync((AtribuirChamadosPaginasViewModel)model, User.GetUsuarioId(), preencherValores: false, ct))
                return NotFound();

            return View(model);
        }

        //==================================================
        // DETALHES
        //==================================================

        /// <summary>
        /// Exibe os detalhes de um chamado.
        /// </summary>
        /// <returns>A view com os detalhes do chamado, ou um resultado de erro quando o chamado não existe.</returns>
        [HttpGet]
        public async Task<IActionResult> DetalhesChamados(int? id, CancellationToken ct = default) //id do chamado
        {
            if (id == null)
                return NotFound();

            var model = await _chamadoService.DetalhesChamadoAsync((int)id, ct);

            if (model == null)
                return NotFound();

            return View(model);
        }
    }
}
