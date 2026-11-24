namespace OS_Engenharia.Exceptions
{
    /// <summary>
    /// Exceção lançada quando uma regra de validação é violada.
    /// </summary>
    public class RegraInvalidaException : Exception
    {
        public string Campo { get; }
        public RegraInvalidaException(string campo, string message) : base(message)
            => Campo = campo;
    }
}
