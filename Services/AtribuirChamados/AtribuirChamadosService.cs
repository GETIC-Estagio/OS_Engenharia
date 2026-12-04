using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.AtribuirChamados;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;

namespace OS_Engenharia.Services.Gestor
{
    /// <summary>
    /// Fornece operações para listar e atribuir chamados.
    /// </summary>
    /// <remarks>Atribui chamados a técnicos e gestores e mantém o histórico de atualizações.</remarks>
    public class AtribuirChamadosService : IAtribuirChamadosService
    {
        private readonly DefaultContext _context;

        public AtribuirChamadosService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista todos os chamados.
        /// </summary>
        /// <param name="busca">Texto usado para filtrar chamados pelo protocolo ou pela sala.</param>
        /// <param name="status">Status usado para filtrar os chamados, ou null para incluir todos os status.</param>
        /// <param name="categoria">Categoria usada para filtrar os chamados, ou null para incluir todas as categorias.</param>
        /// <param name="prioridade">Prioridade usada para filtrar os chamados, ou null para incluir todas as prioridades.</param>
        /// <param name="tecnico">Técnico usado para filtrar os chamados, ou null para incluir chamados atribuídos a todos os técnicos.</param>
        /// <param name="dataInicio">Data inicial usada para filtrar os chamados pela data de criação, ou null para não aplicar limite inicial.</param>
        /// <param name="dataFim">Data final usada para filtrar os chamados pela data de criação, ou null para não aplicar limite final.</param>
        /// <param name="pagina">Número da página a ser retornada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para monitorar a solicitação de cancelamento.</param>
        /// <returns>Uma tupla contendo os chamados da página solicitada, o total de chamados correspondentes aos filtros e o
        /// número da página atual.</returns>
        public async Task<(List<ListarAtribuirChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
            string? busca, int? status, int? categoria, int? prioridade, int? tecnico,
            DateTime? dataInicio, DateTime? dataFim,
            int pagina, int itensPorPagina, CancellationToken ct)
        {
            IQueryable<ChamadoModel> consulta = _context.Chamados;

            // status = null
            // mostra todos
            if (status is not null)
                consulta = consulta.Where(c => (int)c.StatusChamado == status);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            if (categoria is not null)
                consulta = consulta.Where(c => c.CategoriaId == categoria);

            if (prioridade is not null)
                consulta = consulta.Where(c => (int)c.Prioridade! == prioridade);

            if (tecnico is not null)
                consulta = consulta.Where(c => c.TecnicoId == tecnico);

            if (dataInicio is not null)
            {
                var inicio = dataInicio.Value.Date;
                consulta = consulta.Where(c => c.DataCriacao.Date >= inicio);
            }

            if (dataFim is not null)
            {
                var fim = dataFim.Value.Date;
                consulta = consulta.Where(c => c.DataCriacao.Date <= fim);
            }

            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new ListarAtribuirChamadosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Local = c.Andar + "º andar · " + c.Sala,
                    Status = c.StatusChamado.ToString(),
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico != null
                    ? c.Tecnico.Nome
                    : null,
                    Atribuir = c.Tecnico == null,
                    Concluido = c.DataConclusao != null
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }


        /// <summary>
        /// Obtém os detalhes de um chamado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado.</param>
        /// <param name="ct">Token utilizado para cancelar a operação.</param>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        public async Task<DetalhesChamadoSharedViewModel?> DetalhesChamadoAsync(int chamadoId, CancellationToken ct)
        {
            return await _context.Chamados
                .AsNoTracking()
                .Where(c => c.Id == chamadoId)
                .Select(c => new DetalhesChamadoSharedViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Status = c.StatusChamado.ToString(),
                    Prioridade = c.Prioridade,
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico != null ? c.Tecnico.Nome : null,
                    Gestor = c.Gestor != null ? c.Gestor.Nome : null,
                    AbertoEm = c.DataCriacao,
                    ConcluidoEm = c.DataConclusao,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria.Nome,
                    Andar = (int)c.Andar,
                    Sala = c.Sala,
                    Historico = c.Historico
                        .OrderByDescending(h => h.DataCriacao)
                        .Select(h => new HistoricoMeusChamadosDetalhesViewModel
                        {
                            Status = h.StatusChamado.ToString(),
                            Data = h.DataCriacao,
                            Responsavel = h.Responsavel.Nome,
                            Descricao = h.Descricao
                        })
                        .ToList(),
                    Avaliacao = c.Avaliacao == null ? null : new AvaliacaoDetalhesMeusChamadosViewModel
                    {
                        Estrelas = c.Avaliacao.Estrelas,
                        Comentario = c.Avaliacao.Comentario
                    }
                })
                .FirstOrDefaultAsync(ct);
        }



        //public async Task AtribuirChamado(int chamadoId, int tecnicoId, int gestorId)
        //{
        //    var chamado = await _context.Chamados.FindAsync(chamadoId)
        //        ?? throw new KeyNotFoundException($"Chamado {chamadoId} não encontrado.");

        //    var tecnico = await _context.Usuarios.FindAsync(tecnicoId)
        //        ?? throw new KeyNotFoundException($"O técnico de ID: {tecnicoId} não encontrado.");

        //    chamado.TecnicoId = tecnicoId;
        //    chamado.GestorId = gestorId;
        //    chamado.StatusOSId = 2; //atribuido
        //    chamado.DataAtualizacao = DateTime.UtcNow;

        //    var historico = new HistoricoChamadoModel
        //    {
        //        ChamadoId = chamado.Id,
        //        StatusOSId = 2, //atribuido
        //        ResponsavelId = gestorId,
        //        DataCriacao = DateTime.UtcNow
        //    };

        //    _context.Add(historico);
        //    await _context.SaveChangesAsync();
        //}
    }
}
