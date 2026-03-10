using System.Collections.Generic;
using System.Xml.Serialization;

namespace ToyShop.Repositories
{
    public interface IRepository<T> where T : class
    {
        List<T> GetAll(); // read
        T? GetById(int id); // read по id
        void Add(T entity); // create
        void Update(T entity); // update
        void Delete(int Id); // delete
    }
}
