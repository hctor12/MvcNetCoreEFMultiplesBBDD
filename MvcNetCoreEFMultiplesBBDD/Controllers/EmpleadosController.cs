using Microsoft.AspNetCore.Mvc;
using MvcNetCoreEFMultiplesBBDD.Models;
using MvcNetCoreEFMultiplesBBDD.Repositories;

namespace MvcNetCoreEFMultiplesBBDD.Controllers
{
    public class EmpleadosController : Controller
    {
        private IRepositoryEmpleados repo;

        public EmpleadosController(IRepositoryEmpleados repo)
        {
            this.repo = repo;
        }

        public async Task<IActionResult> Index()
        {
            List<EmpleadoView> empleados = await
                this.repo.GetEmpleadosViewAsync();
            return View(empleados);
        }

        public async Task<IActionResult> Details(int id)
        {
            EmpleadoView empleado = await
                this.repo.FindEmpleadoViewAsync(id);
            return View(empleado);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(string apellido, string oficio, int dir, int salario, int comision, string nombreDep)
        {
            await this.repo.InsertEmpleadoAsync(apellido, oficio, dir, salario, comision, nombreDep);
            int id = this.repo.GetMaxID();
            return RedirectToAction("Details", new { id = id });
        }
    }
}
