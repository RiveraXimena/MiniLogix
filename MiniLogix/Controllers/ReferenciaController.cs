using Microsoft.AspNetCore.Mvc;
using MiniLogix.Models;
using MiniLogix.Repositories;


namespace MiniLogix.Controllers
{
    public class ReferenciaController : Controller
    {
        private readonly IReferenciaRepository _repo;
        private readonly IEmpresaRepository _empresaRepo;

        public ReferenciaController(
            IReferenciaRepository repo,
            IEmpresaRepository empresaRepo)
        {
            _repo = repo;
            _empresaRepo = empresaRepo;
        }

        public IActionResult Index()
        {
            var referencias = _repo.ObtenerTodas();
            return View(referencias);
        }

        public IActionResult Create()
        {
            ViewBag.Empresas = _empresaRepo.ObtenerTodas();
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







