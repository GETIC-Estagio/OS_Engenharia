using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Controllers.Extensions;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;
using OS_Engenharia.Services.MeusChamados;

namespace OS_Engenharia.Controllers
{
    
    /// <summary>
    /// Controlador referente as ações de todos os usuários
    /// Poder ver os seus chamados criados
    /// </summary>
    [Authorize(Roles = nameof(EnumPerfil.Solicitante) + "," + nameof(EnumPerfil.Tecnico)
         + "," + nameof(EnumPerfil.Gestor))]
    public class MeusChamadosController : Controller
    {
        private readonly IMeusChamadosService _chamadoService;

        public MeusChamadosController(IMeusChamadosService chamadoService)
        {
            _chamadoService = chamadoService;
        }

        //==================================================
        // LISTAGEM
        //==================================================

        /// <summary>
        /// Exibe os chamados associados ao usuário que os criou.
        /// </summary>
        /// <returns>Uma resposta que exibe os chamados do usuário ou retorna um
        /// desafio quando o usuário não pode ser identificado..</returns>
        [HttpGet]
        public async Task<IActionResult> ListarChamados(
            string? busca, EnumStatusChamado? status, int pagina = 1, int itensPorPagina = 10, CancellationToken ct = default)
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
                Status = status,
                PaginaAtual = paginaAtual,
                ItensPorPagina = itensPorPagina,
                TotalItens = total
            };

            return View(model);
        }

        //==================================================
        // CRIACAO
        //==================================================

        /// <summary>
        /// Abre a página para cadastrar um novo chamado.
        /// </summary>
        /// <returns>A view que contém um novo modelo de chamado.</returns>
        [HttpGet]
        public IActionResult CriarChamado() => View(new AbrirMeusChamadosViewModel());


        /// <summary>
        /// Abre um chamado para o solicitante.
        /// </summary>
        /// <returns>Redireciona para os detalhes do chamado criado, retorna para criação de chamados quando os dados são inválidos ou retorna um
        /// desafio quando o usuário não pode ser identificado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CriarChamado(AbrirMeusChamadosViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            try
            {
                var chamadoId = await _chamadoService.AbrirChamadoAsync(User.GetUsuarioId(), model, ct);
                return RedirectToAction(nameof(DetalhesChamado), new { id = chamadoId });
            }
            catch (RegraInvalidaException ex)
            {
                ModelState.AddModelError(ex.Campo, ex.Message);
                return View(model);
            }
        }

        //==================================================
        // DETALHES
        //==================================================
        
        /// <summary>
        /// Exibe os detalhes de um chamado pertencente ao usuário.
        /// </summary>
        /// <returns>A view com os detalhes do chamado, ou um resultado de erro quando o chamado não existe ou o usuário não está
        /// autenticado.</returns>
        [HttpGet]
        public async Task<IActionResult> DetalhesChamado(int? id, CancellationToken ct = default) //id do chamado
        {
            if (id == null)
                return NotFound();

            var model = await _chamadoService.DetalhesChamadoAsync((int)id, User.GetUsuarioId(), ct);

            if (model == null)
                return NotFound();

            return View(model);
        }

        //==================================================
        // AVALIACAO
        //==================================================
        
        /// <summary>
        /// Avalia um chamado.
        /// </summary>
        /// <remarks>Uma avaliação inválida ou uma violação de regra retorna uma mensagem de erro na
        /// página de detalhes.</remarks>
        /// <returns>Uma resposta de redirecionamento para os detalhes do chamado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AvaliarChamados(AvaliarMeusChamadosViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Avaliação Inválida";
                return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
            }

            try
            {
                await _chamadoService.AvaliarChamadoAsync(User.GetUsuarioId(), model, ct);
                TempData["Sucesso"] = "Avaliação enviada";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
        }

        //==================================================
        // REABRIR
        //==================================================
        
        /// <summary>
        /// Reabre um chamado para o usuário autenticado.
        /// </summary>
        /// <returns>Redireciona para os detalhes do chamado ou solicita a autenticação do usuário.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ReabrirChamados(MotivoChamadosSharedViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar a reabertura";
                return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
            }

            try
            {
                await _chamadoService.ReabrirChamadoAsync(User.GetUsuarioId(), model, ct);
                TempData["Sucesso"] = "Chamado reaberto";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
        }

        //==================================================
        // CONFIRMAR
        //==================================================

        /// <summary>
        /// Confirma a conclusão de um chamado.
        /// </summary>
        /// <remarks>Adiciona uma mensagem de sucesso ou erro aos dados temporários.</remarks>
        /// <returns>Um resultado que redireciona para os detalhes do chamado ou solicita autenticação.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ConfirmarChamados(int idChamado, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar a confirmação";
                return RedirectToAction(nameof(DetalhesChamado), new { id = idChamado });
            }

            try
            {
                await _chamadoService.ConfirmarChamadoAsync(User.GetUsuarioId(), idChamado, ct);
                TempData["Sucesso"] = "Chamado concluído";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(DetalhesChamado), new { id = idChamado });
        }

        //==================================================
        // CANCELAR
        //==================================================
        
        /// <summary>
        /// Cancela um chamado com base nas informações fornecidas.
        /// </summary>
        /// <remarks>Exige um usuário autenticado e retorna uma mensagem de sucesso ou erro por meio de
        /// TempData.</remarks>
        /// <returns>Uma resposta que redireciona para os detalhes do chamado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CancelarChamados(MotivoChamadosSharedViewModel model, CancellationToken ct = default)
        {
            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar o cancelamento";
                return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
            }

            try
            {
                await _chamadoService.CancelarChamadoAsync(User.GetUsuarioId(), model, ct);
                TempData["Sucesso"] = "Chamado cancelado";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(DetalhesChamado), new { id = model.ChamadoId });
        }
    }
}
