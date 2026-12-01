using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.MeusChamados;
using OS_Engenharia.Models.ViewModel.Shared;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.ChamadosAtribuidos
{
    /// <summary>
    /// Representa a paginação da consulta de chamados atribuidos.
    /// </summary>
    public class ListarChamadosAtribuidosViewModel : ListarChamadosSharedViewModel
    {
        public List<ListarChamadosAtribuidosLinhaViewModel> Linhas { get; set; } = new();
        public EnumPrioridade? Prioridade { get; set; }
        public int? Categoria { get; set; }
    }
}
