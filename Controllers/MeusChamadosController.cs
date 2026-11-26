using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.ViewModel.MeusChamados.AbrirChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.AvaliarChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.IndexChamado;
using OS_Engenharia.Models.ViewModel.MeusChamados.ReabrirChamado;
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

        //==================================================
        // RATING
        //==================================================
        
        /// <summary>
        /// Avalia um chamado informado pelo usuário.
        /// </summary>
        /// <remarks>Uma avaliação inválida ou uma violação de regra retorna uma mensagem de erro na
        /// página de detalhes.</remarks>
        /// <param name="model">Dados da avaliação do chamado.</param>
        /// <param name="ct">Token para cancelar a operação.</param>
        /// <returns>Uma resposta de redirecionamento para os detalhes do chamado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Avaliar(AvaliarChamadoViewModel model, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Avaliação Inválida";
                return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
            }

            try
            {
                await _chamadoService.AvaliarChamadoAsync(usuarioId, model, ct);
                TempData["Sucesso"] = "Avaliação enviada";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
        }

        //==================================================
        // REOPEN
        //==================================================
        
        /// <summary>
        /// Reabre um chamado para o usuário autenticado.
        /// </summary>
        /// <param name="model">Os dados necessários para reabrir o chamado.</param>
        /// <param name="ct">Token usado para observar o cancelamento da operação.</param>
        /// <returns>Redireciona para os detalhes do chamado ou solicita a autenticação do usuário.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Reabrir(MotivoChamadoViewModel model, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar a reabertura";
                return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
            }

            try
            {
                await _chamadoService.ReabrirChamadoAsync(usuarioId, model, ct);
                TempData["Sucesso"] = "Chamado reaberto";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
        }

        //==================================================
        // CONFIRM
        //==================================================

        /// <summary>
        /// Confirma a conclusão de um chamado.
        /// </summary>
        /// <remarks>Adiciona uma mensagem de sucesso ou erro aos dados temporários.</remarks>
        /// <param name="idChamado">Identificador do chamado a confirmar.</param>
        /// <param name="ct">Token utilizado para cancelar a operação assíncrona.</param>
        /// <returns>Um resultado que redireciona para os detalhes do chamado ou solicita autenticação.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Confirmar(int idChamado, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();

            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar a confirmação";
                return RedirectToAction(nameof(Details), new { id = idChamado });
            }

            try
            {
                await _chamadoService.ConfirmarChamadoAsync(usuarioId, idChamado, ct);
                TempData["Sucesso"] = "Chamado concluído";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = idChamado });
        }

        //==================================================
        // CANCEL
        //==================================================
        
        /// <summary>
        /// Cancela um chamado com base nas informações fornecidas.
        /// </summary>
        /// <remarks>Exige um usuário autenticado e retorna uma mensagem de sucesso ou erro por meio de
        /// TempData.</remarks>
        /// <param name="model">Dados utilizados para cancelar o chamado.</param>
        /// <param name="ct">Token usado para observar o cancelamento da operação.</param>
        /// <returns>Uma resposta que redireciona para os detalhes do chamado.</returns>
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Cancelar(MotivoChamadoViewModel model, CancellationToken ct = default)
        {
            if (!int.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var usuarioId))
                return Challenge();


            if (!ModelState.IsValid)
            {
                TempData["Erro"] = "Ocorreu um erro ao processar o cancelamento";
                return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
            }

            try
            {

                await _chamadoService.CancelarChamadoAsync(usuarioId, model, ct);
                TempData["Sucesso"] = "Chamado cancelado";
            }
            catch (RegraInvalidaException ex)
            {
                TempData["Erro"] = ex.Message;
            }
            return RedirectToAction(nameof(Details), new { id = model.ChamadoId });
        }
    }
}
