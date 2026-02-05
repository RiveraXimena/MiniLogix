using System.Collections.Generic;
using MiniLogix.Models;

namespace MiniLogix.Repositories
{
    public interface IEmpresaRepository
    {
        // Devuelve todas las empresas
        List<Empresa> ObtenerTodas();
    }
}



