using Microsoft.EntityFrameworkCore;
using MvcNetCoreEFMultiplesBBDD.Data;
using MvcNetCoreEFMultiplesBBDD.Models;
using Oracle.ManagedDataAccess.Client;
using System.Data;

#region STORED PROCEDURES
/*
--ORACLE
create or replace view V_EMPLEADOS
as
    select EMP.EMP_NO, EMP.APELLIDO, EMP.OFICIO
    , EMP.SALARIO, DEPT.DEPT_NO, DEPT.DNOMBRE, DEPT.LOC
    from EMP
    inner join DEPT
    on EMP.DEPT_NO = DEPT.DEPT_NO;

create or replace PROCEDURE SP_ALL_VEMPLEADOS
(p_cursor_empleados OUT SYS_REFCURSOR)
as
    begin
        OPEN p_cursor_empleados FOR
        SELECT * FROM V_EMPLEADOS;
    end;

CREATE OR REPLACE PROCEDURE SP_INSERT_EMPLEADOS
(
    p_apellido  IN VARCHAR2,
    p_oficio    IN VARCHAR2,
    p_dir       IN NUMBER,
    p_salario   IN NUMBER,
    p_comision  IN NUMBER,
    p_nombre    IN VARCHAR2
)
AS
    v_idEmp  NUMBER;
    v_dep    NUMBER;
    v_fecha  DATE;
BEGIN

    SELECT MAX(EMP_NO) + 1
    INTO v_idEmp
    FROM EMP;

    SELECT DEPT_NO
    INTO v_dep
    FROM DEPT
    WHERE DNOMBRE = p_nombre;

    v_fecha := SYSDATE;

    INSERT INTO EMP
    VALUES (v_idEmp, p_apellido, p_oficio, p_dir, v_fecha, p_salario, p_comision, v_dep);

END;
 */
#endregion

namespace MvcNetCoreEFMultiplesBBDD.Repositories
{
    public class RepositoryEmpleadosOracle : IRepositoryEmpleados
    {
        private HospitalContext context;
        public RepositoryEmpleadosOracle(HospitalContext context)
        {
            this.context = context;
        }

        public async Task<List<EmpleadoView>> GetEmpleadosViewAsync()
        {
            string sql = "begin " +
                "SP_ALL_VEMPLEADOS(:p_cursor_empleados);" +
                " end;";
            OracleParameter pamCursor = new OracleParameter();
            pamCursor.ParameterName = "p_cursor_empleados";
            pamCursor.Value = null;
            pamCursor.Direction = ParameterDirection.Output;
            pamCursor.OracleDbType = OracleDbType.RefCursor;
            var consulta = this.context.EmpleadosView.FromSqlRaw(sql, pamCursor);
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
            string sql = "begin SP_INSERT_EMPLEADOS(:apellido, :oficio, :dir, :salario, :comision, :nombre); end;";
            OracleParameter pamApellido = new OracleParameter(":apellido", apellido);
            OracleParameter pamOficio = new OracleParameter(":oficio", oficio);
            OracleParameter pamDir = new OracleParameter(":dir", dir);
            OracleParameter pamSalario = new OracleParameter(":salario", salario);
            OracleParameter pamComision = new OracleParameter(":comision", comision);
            OracleParameter pamNombreDep = new OracleParameter(":nombre", nombreDep);
            await this.context.Database.ExecuteSqlRawAsync(sql, pamApellido, pamOficio, pamDir, pamSalario, pamComision, pamNombreDep);
        }

        public int GetMaxID()
        {
            var consulta = from datos in this.context.EmpleadosView select datos.IdEmpleado;
            return consulta.Max();
        }
    }
}
