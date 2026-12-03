using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services.Gestor
{
    public class AtribuirChamadosService : IAtribuirChamadosService
    {
        private readonly DefaultContext _context;

        public AtribuirChamadosService(DefaultContext context)
        {
            _context = context;
        }

        public async Task<(List<ListarMeusChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarTodosChamadosAsync(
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
                .Select(c => new ListarMeusChamadosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Local = c.Andar + "º andar · " + c.Sala,
                    Status = c.StatusChamado.ToString(),
                    Prazo = c.Prazo,
                    Atualizacao = c.DataAtualizacao,
                    Confirmar = c.StatusChamado == EnumStatusChamado.Concluido
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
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
