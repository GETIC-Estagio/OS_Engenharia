using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados.IndexChamado
{
    /// <summary>
    /// Representa o estado, os filtros e a paginação da consulta de chamados.
    /// </summary>
    public class MeusChamadosViewModel
    {
        public List<ChamadoLinhaViewModel> Linhas { get; set; } = new();

        [StringLength(GlobalVariables.SEARCH)]
        public string? Busca { get; set; }

        public int ItensPorPagina { get; set; } = 10;
        public int Status { get; set; } = 0; //Todos
        public int PaginaAtual { get; set; } = 1;
        public int TotalItens { get; set; }
        public int TotalPaginas => ItensPorPagina > 0
            ? (int)Math.Ceiling(TotalItens / (double)ItensPorPagina)
            : 1;
    }
}
