using Microsoft.AspNetCore.Mvc;
using MiniLogix.Models;
using MiniLogix.Repositories;
using MiniLogix.Models;
using MiniLogix.Repositories;

namespace MiniLogix.Controllers
{
    public class ReferenciaController : Controller
    {
        private readonly IReferenciaRepository _repo;

        public ReferenciaController(IReferenciaRepository repo)
        {
            _repo = repo;
        }

        public IActionResult Index()
        {
            var referencias = _repo.ObtenerTodas();
            return View(referencias);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Referencia referencia)
        {
            _repo.Crear(referencia);
            return RedirectToAction("Index");
        }
    }
}







