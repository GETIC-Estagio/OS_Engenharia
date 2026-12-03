using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Controllers.Extensions;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.ChamadosAtribuidos;
using OS_Engenharia.Services.Tecnico;

namespace OS_Engenharia.Controllers
{
    /// <summary>
    /// Gerencia os chamados atribuídos aos usuários com perfil técnico.
    /// </summary>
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
        
        /// <summary>
        /// Exibe os chamados atribuídos ao usuário atual, aplicando filtros e paginação.
        /// </summary>
        /// <param name="busca">Texto usado para filtrar os chamados.</param>
        /// <param name="status">Status usado para filtrar os chamados.</param>
        /// <param name="categoria">Categoria usada para filtrar os chamados.</param>
        /// <param name="prioridade">Prioridade usada para filtrar os chamados.</param>
        /// <param name="pagina">Número da página a ser exibida.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados exibidos por página.</param>
        /// <param name="ct">Token usado para cancelar a operação.</param>
        /// <returns>Uma visualização contendo a lista paginada de chamados atribuídos.</returns>
        [HttpGet]
        public async Task<IActionResult> Index(
            string? busca, int? status, int? categoria, int? prioridade, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
        {
            itensPorPagina = Math.Clamp(itensPorPagina, 1, 100);
            pagina = Math.Max(pagina, 1);
            busca = busca?.Trim();

            var (linhas, total, paginaAtual) = await _chamadoService
                .ListarChamadoAtribuidosAsync(User.GetUsuarioId(), busca, status, 
                categoria, prioridade, pagina, itensPorPagina, ct);

            var model = new ListarChamadosAtribuidosViewModel
            {
                Linhas = linhas,
                Busca = busca,
                Status = status is not null
                ? (EnumStatusChamado)status
                : null,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total,
                Prioridade = prioridade is not null
                ? (EnumPrioridade)prioridade
                : null,
                Categoria = categoria
            };

            return View(model);
        }

        //==================================================
        // UPDATE
        //==================================================
        
        /// <summary>
        /// Atualiza o andamento de um chamado atribuído.
        /// </summary>
        /// <remarks>Exibe mensagens de sucesso ou erro por meio de TempData.</remarks>
        /// <param name="model">Dados utilizados para atualizar o andamento do chamado.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Um redirecionamento para a ação de listagem dos chamados.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Atualizar(MotivoChamadosAtribuidosViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao atualizar o andamento";
                return RedirectToAction(nameof(Index));
            }

            try
            {
                await _chamadoService.AtualizarAndamentoAsync(User.GetUsuarioId(), model, ct);
                TempData["Sucesso"] = "Chamado atualizado";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(Index));
        }

        //==================================================
        // DETAILS
        //==================================================
        /// <summary>
        /// Exibe os detalhes de um chamado atribuido ao usuario.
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

            var model = await _chamadoService.DetalhesChamadoAsync((int)id, User.GetUsuarioId(), ct);

            if (model == null)
            {
                return NotFound();
            }

            return View(model);
        }

    }
}
