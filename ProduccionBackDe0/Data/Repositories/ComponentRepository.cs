using ProduccionBackDe0.Data.Interfaces;
using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Data.Repositories
{
    public class ComponentRepository : IComponentRepository
    {
        private readonly DbProduccionContext _context;

        public ComponentRepository(DbProduccionContext context)
        {
            _context = context;
        }
        public void Save(Componente componente)
        {
           if(componente.Codigo == 0)
            {
                _context.Componentes.Add(componente);
            }
           else
            {
                _context.Componentes.Update(componente);
            }
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var componente = _context.Componentes.Find(id);
            if (componente != null)
            {
                _context.Componentes.Remove(componente);
                _context.SaveChanges();
            }
        }

        public List<Componente> GetAll()
        {
            return _context.Componentes.ToList();
        }

        public Componente GetById(int id)
        {
            return _context.Componentes.FirstOrDefault(c => c.Codigo == id);
        }

 
    }
}
