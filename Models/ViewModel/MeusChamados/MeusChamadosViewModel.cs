namespace OS_Engenharia.Models.ViewModel.MeusChamados
{
    public class MeusChamadosViewModel
    {
        public List<ChamadoLinhaViewModel> Linhas { get; set; } = new();
        public string? Busca { get; set; }
        public int ItensPorPagina { get; set; } = 10;
        public int Status { get; set; } = 0;
        public int PaginaAtual { get; set; } = 1;
        public int TotalItens { get; set; }
        public int TotalPaginas => ItensPorPagina > 0
            ? (int)Math.Ceiling(TotalItens / (double)ItensPorPagina)
            : 0;
    }
}
