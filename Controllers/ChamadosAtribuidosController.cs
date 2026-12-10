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
        // ATRIBUICOES 
        //==================================================
        
        /// <summary>
        /// Exibe os chamados atribuídos ao técnico.
        /// </summary>
        /// <returns>Uma visualização contendo a lista paginada de chamados atribuídos.</returns>
        [HttpGet]
        public async Task<IActionResult> ChamadosAtribuidos(
            string? busca, EnumStatusChamado? status, int? categoria, EnumPrioridade? prioridade, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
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
                Status = status,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total,
                Prioridade = prioridade,
                Categoria = categoria
            };

            return View(model);
        }

        //==================================================
        // ATUALIZAR E FINALIZAR
        //==================================================
        
        /// <summary>
        /// Atualiza o andamento de um chamado atribuído.
        /// </summary>
        /// <returns>Um redirecionamento para a ação de listagem dos chamados.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AtualizarChamado(MotivoChamadosAtribuidosViewModel model, CancellationToken ct = default)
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
        // DETALHES
        //==================================================
        
        /// <summary>
        /// Exibe os detalhes de um chamado atribuido ao usuario.
        /// </summary>
        /// <returns>A view com os detalhes do chamado, ou um resultado de erro quando o chamado não existe ou o usuário não está
        /// autenticado.</returns>
        [HttpGet]
        public async Task<IActionResult> DetalhesChamado(int? chamadoId, CancellationToken ct = default) 
        {
            if (chamadoId == null)
                return NotFound();

            var model = await _chamadoService.DetalhesChamadoAsync((int)chamadoId, User.GetUsuarioId(), ct);

            if (model == null)
                return NotFound();

            return View(model);
        }

    }
}
