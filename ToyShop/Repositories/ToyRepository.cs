using Microsoft.EntityFrameworkCore;
using ToyShop.Data;
using ToyShop.Models;
using System.Collections.Generic;
using System.Linq;

namespace ToyShop.Repositories
{
    public class ToyRepository : IRepository<Toy>
    {
        private readonly ToyShopContext _context;

        public ToyRepository(ToyShopContext context)
        {
            _context = context;
        }

        public List<Toy> GetAll()
        {
            return _context.Toys.ToList();
        }

        public Toy GetById(int id)
        {
            return _context.Toys.Find(id);
        }
        
        public void Add(Toy toy)
        {
            _context.Toys.Add(toy);
            _context.SaveChanges();
        }

        public void Update(Toy toy)
        {
            _context.Toys.Update(toy);
            _context.SaveChanges();
        }

        public void Delete(int id)
        {
            var toy = _context.Toys.Find(id);
            if (toy != null)
            {
                _context.Toys.Remove(toy);
                _context.SaveChanges();
            }
        }
    }
}
