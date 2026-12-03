namespace OS_Engenharia.Models.BaseModels
{
    /// <summary>
    /// Provem informacao base para modelos conseguirem rastrear suas datas de atualizacao.
    /// </summary>
    public class BaseDateUpdateModel : BaseLogModel
    {
        public DateTime? DataAtualizacao { get; set; }
    }
}
