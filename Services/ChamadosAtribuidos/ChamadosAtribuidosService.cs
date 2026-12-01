using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.ChamadosAtribuidos;

namespace OS_Engenharia.Services.Tecnico
{
    public class ChamadosAtribuidosService : IChamadosAtribuidosService
    {
        private readonly DefaultContext _context;

        public ChamadosAtribuidosService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista os chamados atribuídos ao técnico.
        /// </summary>
        /// <param name="tecnicoId">Identificador do técnico responsável pelos chamados.</param>
        /// <param name="busca">Texto usado para filtrar chamados pelo protocolo ou pela sala.</param>
        /// <param name="status">Identificador do status pelo qual os chamados serão filtrados.</param>
        /// <param name="categoria">Identificador da categoria pela qual os chamados serão filtrados.</param>
        /// <param name="prioridade">Identificador da prioridade pela qual os chamados serão filtrados.</param>
        /// <param name="pagina">Número da página solicitada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tupla contendo a lista paginada de chamados atribuídos, o número total de chamados correspondentes e a
        /// página atual.</returns>
        public async Task<(List<ListarChamadosAtribuidosLinhaViewModel>, int Total, int PaginaAtual)> ListarChamadoAtribuidosAsync(
            int tecnicoId, string? busca, int? status, int? categoria, int? prioridade, int pagina, int itensPorPagina, CancellationToken ct)
        {
            var consulta = _context.Chamados.Where(c => c.TecnicoId == tecnicoId);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            if (status is not null)
                consulta = consulta.Where(c => c.StatusOSId == status);

            if (categoria is not null)
                consulta = consulta.Where(c => c.CategoriaId == categoria);

            //Prioridade sempre marcada, porque é obrigatorio colocar ao atribuir
            if (prioridade is not null)
                consulta = consulta.Where(c => (int)c.Prioridade! == prioridade);


            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new ListarChamadosAtribuidosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Local = c.Andar + "º andar · " + c.Sala,
                    Status = c.StatusOS.Nome,
                    Prazo = c.Prazo,
                    Atualizar = c.DataConclusao != null
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }

        /// <summary>
        /// Atualiza o andamento de um chamado atribuído ao técnico.
        /// </summary>
        /// <param name="tecnicoId">Identificador do técnico responsável pelo chamado.</param>
        /// <param name="model">Dados utilizados para atualizar o status ou concluir o chamado.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task AtualizarAndamentoAsync(int tecnicoId, MotivoChamadosAtribuidosViewModel model, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .Include(c => c.StatusOS)
                .FirstOrDefaultAsync(c => c.Id == model.ChamadoId && c.TecnicoId == tecnicoId, ct);

            if (chamado is null)
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");

            if (chamado.DataConclusao is not null)
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado já foi concluído");

            if (model.Concluir)
            {
                if (!chamado.StatusOS.PermiteEncerramento)
                    throw new RegraInvalidaException(nameof(model.ChamadoId), "O status desse chamado não permite concluí-lo");

                chamado.StatusOSId = (int)EnumStatusChamado.Concluido;
                chamado.DataConclusao = DateTime.Now;
            }
            else
                chamado.StatusOSId = model.Status;

            chamado.DataAtualizacao = DateTime.Now;

            _context.Add(new HistoricoChamadoModel
            {
                ChamadoId = model.ChamadoId,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = tecnicoId,
                Descricao = model.Motivo.Trim()
            });

            await _context.SaveChangesAsync(ct);
        }
    }
}
