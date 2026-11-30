using Microsoft.EntityFrameworkCore;
using OS_Engenharia.Data;
using OS_Engenharia.Enums;
using OS_Engenharia.Exceptions;
using OS_Engenharia.Models.Entities;
using OS_Engenharia.Models.ViewModel.MeusChamados;

namespace OS_Engenharia.Services.MeusChamados
{
    /// <summary>
    /// Fornece operações relacionadas aos chamados de manutenção.
    /// </summary>
    public class MeusChamadosService : IMeusChamadosService
    {
        private readonly DefaultContext _context;

        public MeusChamadosService(DefaultContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Lista os chamados associados a um usuário com filtros de busca e status, aplicando paginação.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário cujos chamados serão listados.</param>
        /// <param name="busca">Texto usado para filtrar os chamados.</param>
        /// <param name="status">Status usado para filtrar os chamados.</param>
        /// <param name="pagina">Número da página a ser retornada.</param>
        /// <param name="itensPorPagina">Quantidade máxima de chamados por página.</param>
        /// <param name="ct">Token usado para cancelar a operação.</param>
        /// <returns>Uma tupla contendo a lista de chamados da página solicitada, o total de chamados encontrados e o número da
        /// página atual.</returns>
        public async Task<(List<MeusChamadosLinhaViewModel> Linhas, int Total, int PaginaAtual)> ListarChamadoUsuarioAsync(
            int usuarioId, string? busca, int? status, int pagina, int itensPorPagina, CancellationToken ct)
        {
            var consulta = _context.Chamados.Where(c => c.SolicitanteId == usuarioId);

            // status = null
            // mostra todos
            if (status is not null)
                consulta = consulta.Where(c => c.StatusOSId == status);

            if (!string.IsNullOrWhiteSpace(busca))
                consulta = consulta.Where(c => c.Protocolo.Contains(busca) || c.Sala.Contains(busca));

            var total = await consulta.CountAsync(ct);

            var totalPagina = Math.Max(1, (int)Math.Ceiling(total / (double)itensPorPagina));
            pagina = Math.Min(pagina, totalPagina);

            var linhas = await consulta
                .OrderByDescending(c => c.DataAtualizacao)
                .ThenByDescending(c => c.Id)
                .Skip((pagina - 1) * itensPorPagina)
                .Take(itensPorPagina)
                .Select(c => new MeusChamadosLinhaViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Categoria = c.Categoria.Nome,
                    Local = c.Andar + "º andar · " + c.Sala,
                    Status = c.StatusOS.Nome,
                    Prazo = c.Prazo,
                    Atualizacao = c.DataAtualizacao,
                    Confirmar = c.StatusOS.PermiteConfirmacao
                })
                .ToListAsync(ct);

            return (linhas, total, pagina);
        }

        /// <summary>
        /// Obtém o próximo número sequencial de protocolo para o ano informado.
        /// </summary>
        /// <remarks>Incrementa atomicamente o contador existente ou inicia um novo contador para o
        /// ano.</remarks>
        /// <param name="ano">Ano associado ao número do protocolo.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação.</param>
        /// <returns>Um número de protocolo no formato "ano-número", com quatro dígitos no valor sequencial.</returns>
        private async Task<string> ProximoNumeroProtocoloAsync(int ano, CancellationToken ct)
        {
            var resultado = await _context.Database
                .SqlQuery<string>($"""
                insert into "os_tbContadorProtocolo" ("iAno", "iUltimoNumero")
                values ({ano}, 1)
                on conflict ("iAno")
                do update set "iUltimoNumero" = "os_tbContadorProtocolo"."iUltimoNumero" + 1
                returning "iAno"::text || '-' || lpad("iUltimoNumero"::text, 4, '0') as "Value"
                """)
                .ToListAsync(ct);
            return resultado.Single();
        }

        /// <summary>
        /// Abre um novo chamado.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário que abriu o chamado.</param>
        /// <param name="model">Dados utilizados para abrir o chamado.</param>
        /// <param name="ct">Token para monitorar o cancelamento da operação.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona. O resultado contém o identificador do chamado aberto.</returns>
        public async Task<int> AbrirChamadoAsync(int usuarioId, AbrirMeusChamadosViewModel model, CancellationToken ct)
        {
            await using var transacao = await _context.Database.BeginTransactionAsync(ct);

            if (!await _context.Categorias.AnyAsync(c => c.Id == model.CategoriaId, ct))
            {
                throw new RegraInvalidaException(nameof(model.CategoriaId),"Categoria Inválida");
            }

            var protocolo = await ProximoNumeroProtocoloAsync(DateTime.Now.Year, ct);
            
            var chamado = new ChamadoModel
            {
                SolicitanteId = usuarioId,
                CategoriaId = model.CategoriaId,
                Andar = (int)model.Andar,
                Sala = model.Sala,
                Descricao = model.Descricao,
                Protocolo = protocolo
            };

            _context.Add(chamado);
            await _context.SaveChangesAsync(ct);

            var historico = new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = chamado.SolicitanteId
            };

            _context.Add(historico);
            await _context.SaveChangesAsync(ct);

            await transacao.CommitAsync(ct);

            return chamado.Id;
        }

        /// <summary>
        /// Obtém os detalhes de um chamado para o usuário especificado.
        /// </summary>
        /// <param name="chamadoId">Identificador do chamado.</param>
        /// <param name="usuarioId">Identificador do usuário autorizado a consultar o chamado.</param>
        /// <param name="ct">Token utilizado para cancelar a operação.</param>
        /// <returns>Os detalhes do chamado ou null quando o chamado não existir ou não estiver acessível ao usuário.</returns>
        public async Task<DetalhesMeusChamadoViewModel?> DetalhesChamadoAsync(int chamadoId, int usuarioId, CancellationToken ct)
        {
            return await _context.Chamados
                .AsNoTracking()
                .Where(c => c.Id == chamadoId && c.SolicitanteId == usuarioId)
                .Select(c => new DetalhesMeusChamadoViewModel
                {
                    Id = c.Id,
                    Protocolo = c.Protocolo,
                    Status = c.StatusOS.Nome,
                    Prioridade = c.Prioridade,
                    Prazo = c.Prazo,
                    Solicitante = c.Solicitante.Nome,
                    Tecnico = c.Tecnico != null ? c.Tecnico.Nome : null,
                    Gestor = c.Gestor != null ? c.Gestor.Nome : null,
                    AbertoEm = c.DataCriacao,
                    ConcluidoEm = c.DataConclusao,
                    Descricao = c.Descricao,
                    Categoria = c.Categoria.Nome,
                    Andar = c.Andar,
                    Sala = c.Sala,
                    Historico = c.Historico
                        .OrderByDescending(h => h.DataCriacao)
                        .Select(h => new HistoricoMeusChamadosDetalhesViewModel
                        {
                            Status = h.StatusOS.Nome,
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

        /// <summary>
        /// Avalia um chamado concluído do solicitante.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário solicitante.</param>
        /// <param name="model">Dados da avaliação do chamado.</param>
        /// <param name="ct">Token para observar o cancelamento da operação.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task AvaliarChamadoAsync(int usuarioId, AvaliarMeusChamadosViewModel model, CancellationToken ct)
        {

            var chamado = await _context.Chamados
                .Where(c => c.Id == model.ChamadoId && c.SolicitanteId == usuarioId)
                .Select(c => new
                {
                    c.DataConclusao,
                    JaAvaliado = c.Avaliacao != null
                })
                .FirstOrDefaultAsync(ct);

            if (chamado is null)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");
            }

            if (chamado.DataConclusao is null)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Só é possível avaliar chamados concluídos");
            }

            if (chamado.JaAvaliado)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Este chamado já foi avaliado");
            }

            var avaliacao = new AvaliacaoModel
            {
                ChamadoId = model.ChamadoId,
                Estrelas = model.Estrelas,
                Comentario = model.Comentario != null
                ? model.Comentario.Trim()
                : null
            };
            _context.Add(avaliacao);
            await _context.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Reabre um chamado concluído e registra o motivo da reabertura.
        /// </summary>
        /// <param name="usuarioId">Identificador do solicitante responsável pela solicitação.</param>
        /// <param name="model">Dados necessários para reabrir o chamado.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task ReabrirChamadoAsync(int usuarioId, MotivoMeusChamadoViewModel model, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .Include(c => c.Avaliacao)
                .FirstOrDefaultAsync(c => c.Id == model.ChamadoId && c.SolicitanteId == usuarioId, ct);

            if (chamado is null)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");
            }

            if (chamado.DataConclusao is null)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Só é possível reabrir chamados concluídos");
            }

            if (chamado.Confirmado)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado já foi confirmado");
            }

            chamado.StatusOSId = (int)EnumStatusChamado.Aberto;
            chamado.DataConclusao = null;
            chamado.Prazo = null;
            chamado.DataAtualizacao = DateTime.Now;

            //Chamado reaberto precisa ser reatribuido também
            chamado.TecnicoId = null;
            chamado.GestorId = null;

            if (chamado.Avaliacao is not null)
            {
                _context.Remove(chamado.Avaliacao);
            }

            _context.Add(new HistoricoChamadoModel
            {
                ChamadoId = model.ChamadoId,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = usuarioId,
                Descricao = model.Motivo.Trim()
            });

            await _context.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Confirma a conclusão de um chamado pertencente ao solicitante e registra a confirmação no histórico.
        /// </summary>
        /// <param name="usuarioId">Identificador do solicitante responsável pela confirmação.</param>
        /// <param name="chamadoId">Identificador do chamado a confirmar.</param>
        /// <param name="ct">Token que cancela a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task ConfirmarChamadoAsync(int usuarioId, int chamadoId, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .Include(c => c.StatusOS)
                .FirstOrDefaultAsync(c => c.Id == chamadoId && c.SolicitanteId == usuarioId, ct);

            if (chamado is null)
            {
                throw new RegraInvalidaException(nameof(chamadoId), "Chamado não encontrado");
            }

            if (chamado.DataConclusao is null)
            {
                throw new RegraInvalidaException(nameof(chamadoId), "Só é possível confirmar chamados concluídos");
            }

            if (!chamado.StatusOS.PermiteConfirmacao)
            {
                throw new RegraInvalidaException(nameof(chamadoId), "Esse chamado não pode ser confirmado");   
            }
            
            chamado.Confirmado = true;
            chamado.DataAtualizacao = DateTime.Now;

            _context.Add(new HistoricoChamadoModel
            {
                ChamadoId = chamado.Id,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = usuarioId,
                Descricao = "Chamado confirmado"
            });

            await _context.SaveChangesAsync(ct);
        }

        /// <summary>
        /// Cancela um chamado solicitado pelo usuário.
        /// </summary>
        /// <param name="usuarioId">Identificador do usuário solicitante.</param>
        /// <param name="model">Dados de cancelamento do chamado.</param>
        /// <param name="ct">Token usado para cancelar a operação assíncrona.</param>
        /// <returns>Uma tarefa que representa a operação assíncrona.</returns>
        public async Task CancelarChamadoAsync(int usuarioId, MotivoMeusChamadoViewModel model, CancellationToken ct)
        {
            var chamado = await _context.Chamados
                .Include(c => c.StatusOS)
                .FirstOrDefaultAsync(c => c.Id == model.ChamadoId && c.SolicitanteId == usuarioId, ct);

            if (chamado is null)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Chamado não encontrado");
            }

            if (chamado.StatusOS.PermiteCancelar is false)
            {
                throw new RegraInvalidaException(nameof(model.ChamadoId), "Este chamado não pode mais ser cancelado");
            }

            chamado.StatusOSId = (int)EnumStatusChamado.Cancelado;
            chamado.DataAtualizacao = DateTime.Now;

            _context.Add(new HistoricoChamadoModel
            {
                ChamadoId = model.ChamadoId,
                StatusOSId = chamado.StatusOSId,
                ResponsavelId = chamado.SolicitanteId,
                Descricao = model.Motivo.Trim()
            });

            await _context.SaveChangesAsync(ct);
        }
    }
}
