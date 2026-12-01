using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.Shared
{
    /// <summary>
    /// Representa a paginação da consulta de chamados.
    /// </summary>
    public class ListarChamadosSharedViewModel
    {
        [StringLength(GlobalVariables.SEARCH)]
        public string? Busca { get; set; }

        public int ItensPorPagina { get; set; } = 10;
        public EnumStatusChamado? Status { get; set; }
        public int PaginaAtual { get; set; } = 1;
        public int TotalItens { get; set; }
        public int TotalPaginas => ItensPorPagina > 0
            ? (int)Math.Ceiling(TotalItens / (double)ItensPorPagina)
            : 1;
    }
}
