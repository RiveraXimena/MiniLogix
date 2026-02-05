using System.Collections.Generic;
using MiniLogix.Models;

namespace MiniLogix.Repositories
{
    public interface IReferenciaRepository
    {
        List<Referencia> ObtenerTodas();
        void Crear(Referencia referencia);
    }
}




