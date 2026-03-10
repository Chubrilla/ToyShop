using ToyShop.Models;
using ToyShop.Repositories;
using ToyShop.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace ToyShop.Services
{
    public class ToyService
    {
        private readonly IRepository<Toy> _repository;

        public ToyService(IRepository<Toy> repository)
        {
            _repository = repository;
        }

        //Create
        public ToyDTO CreateToy(CreateToyDTO dto)
        {
            var toy = new Toy
            {
                Name = dto.Name,
                Price = dto.Price,
                StockQuantity = dto.StockQuantity
            };

            _repository.Add(toy);               // после этого toy.Id уже заполнен EF Core

            return new ToyDTO
            {
                Id = toy.Id,
                Name = toy.Name,
                Price = toy.Price,
                StockQuantity = toy.StockQuantity
            };
        }

        //Read all
        public List<ToyDTO> GetAllToys()
        {
            var toys = _repository.GetAll();
            return toys.Select(t => new ToyDTO
            {
                Id = t.Id,
                Name = t.Name,
                Price = t.Price,
                StockQuantity = t.StockQuantity
            }).ToList();
        }

        //Read id
        public ToyDTO GetToyById(int id)
        {
            var toy = _repository.GetById(id);
            if (toy == null) return null;

            return new ToyDTO
            {
                Id = toy.Id,
                Name = toy.Name,
                Price = toy.Price,
                StockQuantity = toy.StockQuantity
            };
        }

        //Update
        public void UpdateToy(int id, UpdateToyDTO dto)
        {
            var toy = _repository.GetById(id);
            if (toy == null) return;

            toy.Name = dto.Name;
            toy.Price = dto.Price;
            toy.StockQuantity = dto.StockQuantity;

            _repository.Update(toy);
        }

        public void DeleteToy(int id)
        {
            _repository.Delete(id);
        }
    }
}
