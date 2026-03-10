using ToyShop.DTOs;
using ToyShop.Repositories;
using ToyShop.Models;

namespace ToyShop.Services
{
    public class ClientService
    {
        private readonly IRepository<Client> _repository;

        public ClientService(IRepository<Client> repository)
        {
            _repository = repository;
        }

        //Create
        public void CreateClient(CreateClientDTO dto)
        {
            var client = new Client
            {
                FirstName = dto.FirstName,
                LastName = dto.LastName,
                Email = dto.Email,
                Phone = dto.Phone,
                Address = dto.Address
            };
            _repository.Add(client);
        }

        //Read
        public List<ClientDTO> GetAllClients()
        {
            var clients = _repository.GetAll();
            return clients.Select(c => new ClientDTO
            {
                Id = c.Id,
                FirstName = c.FirstName,
                LastName = c.LastName,
                Email = c.Email,
                Phone = c.Phone,
                Address = c.Address
            }).ToList();
        }

        //Read Id
        public ClientDTO? GetClientById(int id)
        {
            var client = _repository.GetById(id);
            if (client == null) return null;

            return new ClientDTO
            {
                Id = client.Id,
                FirstName = client.FirstName,
                LastName = client.LastName,
                Email = client.Email,
                Phone = client.Phone,
                Address = client.Address
            };
        }
        public void UpdateClient(int id, UpdateClientDTO dto)
        {
            var client = _repository.GetById(id);
            if (client != null)
            {
                client.FirstName = dto.FirstName;
                client.LastName = dto.LastName;
                client.Email = dto.Email;
                client.Phone = dto.Phone;
                client.Address = dto.Address;
                _repository.Update(client);
            }
        }

        //Delete
        public void DeleteClient(int id)
        {
            _repository.Delete(id);
        }
    }
}
