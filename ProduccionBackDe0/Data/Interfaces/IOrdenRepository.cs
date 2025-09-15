using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Data.Interfaces
{
    public interface IOrdenRepository
    {
        Task<List<OrdenesProduccion>> GetAll();
        OrdenesProduccion GetById(int id );
        Task<bool> Save(OrdenesProduccion orden);
        Task<bool> Delete(int id);

        Task<OrdenesProduccion> ValidarOrden(string estado, DateOnly fecha);
    }
}
