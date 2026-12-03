using OS_Engenharia.Enums;
using OS_Engenharia.Models.ViewModel.Shared;
using System.ComponentModel.DataAnnotations;

namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    /// <summary>
    /// Representa a paginação da consulta dos meus chamados.
    /// </summary>
    public class ListarMeusChamadosViewModel : ListarChamadosSharedViewModel
    {
        public List<ListarMeusChamadosLinhaViewModel> Linhas { get; set; } = new(); 
    }
}
