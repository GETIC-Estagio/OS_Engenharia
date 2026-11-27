using OS_Engenharia.Enums;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    /// <summary>
    /// Representa o estado, os filtros e a paginação da consulta de chamados.
    /// </summary>
    public class MeusChamadosDetalhesViewModel
    {
        public List<MeusChamadosLinhaViewModel> Linhas { get; set; } = new();

        [StringLength(GlobalVariables.SEARCH)]
        public string? Busca { get; set; }

        public int ItensPorPagina { get; set; } = 10;
        public EnumStatusChamado? Status { get; set; } //null = todos
        public int PaginaAtual { get; set; } = 1;
        public int TotalItens { get; set; }
        public int TotalPaginas => ItensPorPagina > 0
            ? (int)Math.Ceiling(TotalItens / (double)ItensPorPagina)
            : 1;
    }
}
