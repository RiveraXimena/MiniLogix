using System.Collections.Generic;
using System.Linq;
using MiniLogix.Data;
using MiniLogix.Models;

namespace MiniLogix.Repositories
{
    public class EmpresaRepository : IEmpresaRepository
    {
        private readonly AppDbContext _context;

        public EmpresaRepository(AppDbContext context)
        {
            _context = context;
        }

        public List<Empresa> ObtenerTodas()
        {
            return _context.Empresa.ToList();
        }
    }
}

