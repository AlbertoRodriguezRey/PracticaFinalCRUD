using Microsoft.AspNetCore.Mvc;
using PracticaFinalCRUD.Models;
using PracticaFinalCRUD.Repositories;

namespace PracticaFinalCRUD.Controllers
{
    public class UsuarioController : Controller
    {
        private RepositoryUsuario repo;

        public UsuarioController()
        {
            this.repo = new RepositoryUsuario();
        }

        public IActionResult Index()
        {
            List<UsuarioTajamar> usuarios = this.repo.GetUsuarios();
            return View(usuarios);
        }

        public IActionResult Details(int idUsuario)
        {
            DetalleUsuario detalle = this.repo.FindUsuario(idUsuario);
            return View(detalle);
        }
    }
}
