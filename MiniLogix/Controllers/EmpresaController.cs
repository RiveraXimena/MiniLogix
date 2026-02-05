using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc;

using MiniLogix.Models;
using MiniLogix.Repositories;

namespace MiniLogix.Controllers
{
    public class EmpresaController : Controller
    {
        private readonly IEmpresaRepository _empresaRepo;

        public EmpresaController(IEmpresaRepository empresaRepo)
        {
            _empresaRepo = empresaRepo;
        }

        // GET: /Empresa/Index
        public IActionResult Index()
        {
            List<Empresa> empresas = _empresaRepo.ObtenerTodas();
            return View(empresas);
        }
    }
}
