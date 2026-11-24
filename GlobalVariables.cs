/// <summary>
/// Fornece constantes globais usadas pela aplicação, com valores baseados no banco de dados.
/// </summary>
public static  class GlobalVariables
{

    //Valor maximo = 250
    public const int NAME = 200;
    
    //Valor maximo = 254
    public const int EMAIL = 254;

    //Valor maximo = 15
    public const int PHONE = 15;

    //PassowrdHasher tem como valor fixo de 84 caracteres,
    //mas o tamanho no banco é maior caso esse número aumente no futuro
    //Valor maximo = 300
    public const int PASSWORD = 84;

    //Valor maximo = 2000
    public const int DESCRIPTION = 1500;

    //Valor maximo = 100
    public const int ROOM = 50;

    //Valor maximo = 11
    public const int PROTOCOL = 11;

    //Valor maximo = 300
    public const int COMMENTARY = 250;

    //Valor maximo = 250
    //Usado somente no log, para saber de onde veio o erro
    public const int ENTITY = 250;

    //Não presente no BD,
    //usado somente para a busca de chamado
    public const int SEARCH = 100;
}