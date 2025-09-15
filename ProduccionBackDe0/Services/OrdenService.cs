using Microsoft.EntityFrameworkCore;
using ProduccionBackDe0.Data.Interfaces;
using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Services
{
    public class OrdenService : IOrdenService
    {
        private readonly IOrdenRepository _ordenRepository;

        private readonly DbProduccionContext _context = new DbProduccionContext();

        public OrdenService(IOrdenRepository repo)
        {
             _ordenRepository = repo;
        }
        public async Task<bool> Delete(int id)
        {
            return await _ordenRepository.Delete(id);
        }

        public async Task<List<OrdenesProduccion>> GetAll()
        {
            return await _context.OrdenesProduccions
        .Include(o => o.DetallesOrdens)
        .ToListAsync();
        }

        public OrdenesProduccion? GetById(int id)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Save(OrdenesProduccion orden)
        {
            return await _ordenRepository.Save(orden);
        }

        public async Task<bool> ValidarOrden(string estado, DateOnly fecha)
        {
            var valido = await _ordenRepository.ValidarOrden(estado, fecha);
            return valido != null;
        }

        public async Task<List<OrdenesProduccion>> GetOrdenesPorFecha(DateOnly fecha)
        {
            var lst = await _ordenRepository.GetAll();
            return lst.Where(o => o.Fecha >= fecha).ToList();
        }
    }
}
