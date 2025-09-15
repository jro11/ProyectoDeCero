using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Services
{
    public interface IOrdenService
    {
        Task<List<OrdenesProduccion>> GetAll();
        OrdenesProduccion? GetById(int id);
        Task<bool> Save(OrdenesProduccion orden);
        Task<bool> Delete(int id);

        Task<bool> ValidarOrden(string estado, DateOnly fecha);
    }
}
