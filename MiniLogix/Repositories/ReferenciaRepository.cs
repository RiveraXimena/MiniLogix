using System.Collections.Generic;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using MiniLogix.Data;
using MiniLogix.Models;

namespace MiniLogix.Repositories
{
    public class ReferenciaRepository : IReferenciaRepository
    {
        private readonly AppDbContext _context;

        public ReferenciaRepository(AppDbContext context)
        {
            _context = context;
        }

        // Obtener todas las referencias con la empresa incluida
        public List<Referencia> ObtenerTodas()
        {
            return _context.Referencia
                .Include(r => r.Empresa)
                .ToList();
        }

        // Insertar usando el SP
        public void Crear(Referencia referencia)
        {
            // Se llama al SP que ya está en MySQL
            _context.Database.ExecuteSqlRaw(
                "CALL sp_referencia_insertar({0}, {1}, {2}, {3}, {4})",
                referencia.NumeroReferencia,
                referencia.Aduana,
                referencia.TipoTrafico,
                referencia.Estatus,
                referencia.IdEmpresa
            );
        }
    }
}









