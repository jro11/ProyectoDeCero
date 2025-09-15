using Microsoft.EntityFrameworkCore;
using ProduccionBackDe0.Data.Interfaces;
using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Data.Repositories
{
    public class OrdenRepository : IOrdenRepository
    {
        private readonly DbProduccionContext _context;
        public OrdenRepository(DbProduccionContext context)
        {
            _context = context;
        }

        public async Task<bool> Delete(int id)
        {
            var orden = await _context.OrdenesProduccions.FindAsync(id);
            if (orden != null)
            {
                if (orden.Estado != "Finalizada" && orden.Estado != "Cancelada")
                {
                    orden.Estado = "Cancelada";
                    _context.OrdenesProduccions.Update(orden);
                    return await _context.SaveChangesAsync() > 0;
                }
                else
                    return false;
            }
            else
            {
                return false;
            }
        }

        public async Task<List<OrdenesProduccion>> GetAll()
        {
            return await _context.OrdenesProduccions.ToListAsync();
        }

        public OrdenesProduccion GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Save(OrdenesProduccion orden)
        {
           if(orden.NroOrden == 0)
           {
                orden.Estado = "Creada";
                _context.OrdenesProduccions.Add(orden);
           }
           else
           {
                 _context.OrdenesProduccions.Update(orden);
           }
           return await _context.SaveChangesAsync() > 0;//El savechanges devuelve la cantidad de filas afectadas

        }

        public async Task<OrdenesProduccion?> ValidarOrden(string estado, DateOnly fecha)
        {
           return await _context.OrdenesProduccions.FirstOrDefaultAsync(o => o.Fecha >= fecha && o.Estado == estado);
            
        }
    }
}
