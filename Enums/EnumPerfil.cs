namespace OS_Engenharia.Enums
{
    /// <summary>
    /// Define os perfis de usuário disponíveis no sistema.
    /// </summary>
    public enum EnumPerfil
    {
        /// <summary>
        /// Usuário padrão, solicita um serviço
        /// </summary>
        Solicitante = 1,

        /// <summary>
        /// Usuário responsável pela execução de serviços técnicos.
        /// </summary>
        Tecnico,

        /// <summary>
        /// Usuário responsável pela gestão do sistema 
        /// e atribuição de chamados.
        /// </summary>
        Gestor,

        /// <summary>
        /// Super usuário sendo capaz de modificar todo o conteúdo do sistema.
        /// </summary>
        Administrador
    }
}
