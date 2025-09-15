using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ProduccionBackDe0.Domain.Models;

namespace ProduccionBackDe0.Data.Interfaces
{
    public interface IComponentRepository
    {
        List<Componente> GetAll();
        Componente GetById(int id);
        void Save(Componente componente);
        void Delete(int id);
    }
}
