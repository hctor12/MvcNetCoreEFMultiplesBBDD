using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;

#region STORED PROCEDURES
/*
--SQL SERVER
create view V_EMPLEADOS
as
	select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO
	, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE
	, DEPT.LOC
	from EMP 
	inner join DEPT
	on EMP.DEPT_NO = DEPT.DEPT_NO
go

create procedure SP_ALL_VEMPLEADOS
as
	select * from V_EMPLEADOS
go

CREATE PROCEDURE SP_INSERT_EMPLEADOS
(@apellido NVARCHAR(50),
@oficio NVARCHAR(50),
@dir INT, 
@salario INT, 
@comision INT, 
@nombre NVARCHAR(50)
)
as
    DECLARE @idEmp INT;
    DECLARE @dep INT;
    DECLARE @fecha DATETIME;

    select @idEMP = (MAX(EMP_NO) + 1) FROM EMP;
    
    select @dep = DEPT_NO FROM DEPT WHERE DNOMBRE = @nombre;
    select @fecha = GETDATE();

    INSERT INTO EMP 
    VALUES (@idEmp, @apellido, @oficio, @dir, @fecha, @salario, @comision, @dep);

go
 */
#endregion

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosSQLServer : IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosSQLServer(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<EmpleadoView>> GetEmpleadosViewAsync()
        {
            string sql = "SP_ALL_VEMPLEADOS";
            var consulta = this.context.EmpleadosView.FromSqlRaw(sql);
            return await consulta.ToListAsync();

            //var consulta = from datos in this.context.EmpleadosView
            //               select datos;
            //return await consulta.ToListAsync();
        }

        public async Task<EmpleadoView> FindEmpleadoViewAsync(int idEmpleado)
        {
            var consulta = from datos in this.context.EmpleadosView
                           where datos.IdEmpleado == idEmpleado
                           select datos;
            return await consulta.FirstOrDefaultAsync();
        }

        public async Task InsertEmpleadoAsync(string apellido, string oficio, int dir, int salario, int comision, string nombreDep)
        {
            string sql = "SP_INSERT_EMPLEADOS @apellido, @oficio, @dir, @salario, @comision, @nombre";
            SqlParameter pamApellido = new SqlParameter("@apellido", apellido);
            SqlParameter pamOficio = new SqlParameter("@oficio", oficio);
            SqlParameter pamDir = new SqlParameter("@dir", dir);
            SqlParameter pamSalario = new SqlParameter("@salario", salario);
            SqlParameter pamComision = new SqlParameter("@comision", comision);
            SqlParameter pamNombreDep = new SqlParameter("@nombre", nombreDep);
            await this.context.Database.ExecuteSqlRawAsync(sql, pamApellido, pamOficio, pamDir, pamSalario, pamComision, pamNombreDep);
        }

        public int GetMaxID()
        {
            var consulta = from datos in this.context.EmpleadosView select datos.IdEmpleado;
            return consulta.Max();
        }
    }
}
