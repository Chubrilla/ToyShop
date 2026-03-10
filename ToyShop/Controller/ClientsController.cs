using Microsoft.AspNetCore.Mvc;
using ToyShop.DTOs;
using ToyShop.Services;

namespace ToyShop.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClientsController : ControllerBase
    {
        private readonly ClientService _clientService;

        public ClientsController(ClientService clientService)
        {
            _clientService = clientService;
        }

        // GET: api/clients
        [HttpGet]
        public IActionResult GetClients()
        {
            var clients = _clientService.GetAllClients();
            return Ok(clients);
        }

        // GET: api/clients/5
        [HttpGet("{id}")]
        public IActionResult GetClient(int id)
        {
            var client = _clientService.GetClientById(id);
            if (client == null) return NotFound();
            return Ok(client);
        }

        // POST: api/clients
        [HttpPost]
        public IActionResult CreateClient(CreateClientDTO dto)
        {
            _clientService.CreateClient(dto);
            return CreatedAtAction(nameof(GetClient), new { id = 0 }, dto);
        }

        // PUT: api/clients/5
        [HttpPut("{id}")]
        public IActionResult UpdateClient(int id, UpdateClientDTO dto)
        {
            var client = _clientService.GetClientById(id);
            if (client == null) return NotFound();

            _clientService.UpdateClient(id, dto);
            return NoContent();
        }

        // DELETE: api/clients/5
        [HttpDelete("{id}")]
        public IActionResult DeleteClient(int id)
        {
            var client = _clientService.GetClientById(id);
            if (client == null) return NotFound();

            _clientService.DeleteClient(id);
            return NoContent();
        }
    }
}
