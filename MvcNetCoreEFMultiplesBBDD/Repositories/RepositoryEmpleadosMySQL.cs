using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;

#region STORED PROCEDURES
/*
--MySQL
create view V_EMPLEADOS as
select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO
, EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE
, DEPT.LOC
from EMP 
inner join DEPT
on EMP.DEPT_NO = DEPT.DEPT_NO
 */

/*DELIMITER //
CREATE PROCEDURE SP_ALL_VEMPLEADOS()
begin
	select * from V_EMPLEADOS;
end //
DELIMITER ;*/

/*
DELIMITER //

CREATE PROCEDURE SP_INSERT_EMPLEADOS(
    IN apellido VARCHAR(50), 
    IN oficio VARCHAR(50), 
    IN dir INT, 
    IN salario INT, 
    IN comision INT, 
    IN nombre VARCHAR(50)
)
BEGIN
    DECLARE idEmp INT;
    DECLARE dep INT;
    DECLARE fecha DATETIME;

    SELECT MAX(EMP_NO) + 1 INTO idEmp FROM EMP;

    SELECT DEPT_NO INTO dep 
    FROM DEPT 
    WHERE DNOMBRE = nombre;

    SET fecha = NOW();

    INSERT INTO EMP 
    VALUES (idEmp, apellido, oficio, dir, fecha, salario, comision, dep);

END //

DELIMITER ;
 */
#endregion

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosMySQL : IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosMySQL(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<EmpleadoView>> GetEmpleadosViewAsync()
        {
            string sql = "CALL SP_ALL_VEMPLEADOS();";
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
            string sql = "CALL SP_INSERT_EMPLEADOS({0}, {1}, {2}, {3}, {4}, {5})";
            await this.context.Database.ExecuteSqlRawAsync(sql, apellido, oficio, dir, salario, comision, nombreDep);
        }

        public int GetMaxID()
        {
            var consulta = from datos in this.context.EmpleadosView select datos.IdEmpleado;
            return consulta.Max();
        }
    }
}
