using Microsoft.EntityFrameworkCore.Metadata;
using ProduccionBackDe0.Data.Interfaces;
using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Services
{
    public class ComponentService : IComponentService
    {
        private readonly IComponentRepository _componentRepository;

        public ComponentService(IComponentRepository repository)
        {
            _componentRepository = repository;
        }
        public void Delete(int id)
        {
             _componentRepository.Delete(id);
        }

        public List<Componente> GetAll()
        {
            return _componentRepository.GetAll();
        }

        public Componente? GetById(int id)
        {
            return _componentRepository.GetById(id);
        }

        public void Save(Componente componente)
        {
            _componentRepository.Save(componente);
        }
    }
}
