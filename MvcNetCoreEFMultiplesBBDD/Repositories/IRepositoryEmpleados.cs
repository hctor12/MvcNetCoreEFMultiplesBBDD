using MvcNetCoreEFMultiplesBBDD.Models;

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public interface IRepositoryEmpleados
    {
        Task<List<EmpleadoView>> GetEmpleadosViewAsync();
        Task<EmpleadoView> FindEmpleadoViewAsync(int idEmpleado);
        Task InsertEmpleadoAsync(string apellido, string oficio, int dir, int salario, int comision, string nombreDep);
        int GetMaxID();
    }
}
