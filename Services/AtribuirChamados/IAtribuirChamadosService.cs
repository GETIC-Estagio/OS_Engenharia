using OS_Engenharia.Models;

namespace OS_Engenharia.Services.Gestor
{
    public interface IAtribuirChamadosService
    {
        //Task<List<ChamadoModel>> ListarTodosChamadosAsync();
        Task AtribuirChamado(int chamadoId, int tecnicoId, int gestorId);
        //Task ReatribuirChamado(int chamadoId, int tecnicoId, int gestorId);
    }
}
