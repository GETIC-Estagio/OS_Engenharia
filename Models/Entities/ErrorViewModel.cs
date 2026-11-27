namespace OS_Engenharia.Models.Entities
{
    /// <summary>
    /// Fornece os dados de identificação da solicitação para a página de erro.
    /// </summary>
    public class ErrorViewModel
    {
        public string? RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }
}
