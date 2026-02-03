using Microsoft.AspNetCore.Mvc;
using PracticaFinalCRUD.Models;
using PracticaFinalCRUD.Repositories;

namespace PracticaFinalCRUD.Controllers
{
    
    public class PlantillaController : Controller
    {
        private RepositoryPlantilla repo;

        public PlantillaController()
        {
            this.repo = new RepositoryPlantilla();
        }

        public IActionResult Index()
        {
            List<Plantilla> plantillas = this.repo.GetPlantillas();
            return View(plantillas);
        }

        public IActionResult Details(int empleado_no)
        {
            Plantilla plantilla = this.repo.FindPlantilla(empleado_no);
            return View(plantilla);
        }

        public IActionResult DatosPlantilla(string funcion)
        {
            List<string> funciones = this.repo.GetFunciones();
            ViewData["FUNCIONES"] = funciones;
            ResumenPlantilla resumen = this.repo.GetPlantillaFuncion(funcion);
            return View(resumen);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(Plantilla plantilla)
        {
            await this.repo.UpsertPlantillaAsync(plantilla);
            return RedirectToAction("Index");
        }
    }
}
