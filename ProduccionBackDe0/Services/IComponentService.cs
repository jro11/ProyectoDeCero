using ProduccionBackDe0.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ProduccionBackDe0.Services
{
    public interface IComponentService
    {
        List<Componente> GetAll();
        Componente? GetById(int id);
        void Save(Componente componente);
        void Delete(int id);
    }
}
