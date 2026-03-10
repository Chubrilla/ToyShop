using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ToyShop.DTOs;
using ToyShop.Services;

namespace ToyShop.Controllers.Api      // ← правильное пространство имён (было Controller → Controllers.Api)
{
    [ApiController]
    [Route("api/[controller]")]
    public class ToysController : ControllerBase
    {
        private readonly ToyService _toyService;

        public ToysController(ToyShop.Services.ToyService toyService)
        {
            _toyService = toyService;
        }

        // GET: api/toys
        [HttpGet]
        public IActionResult GetToys()
        {
            var toys = _toyService.GetAllToys();
            return Ok(toys);
        }

        // GET: api/toys/5
        [HttpGet("{id}")]
        public IActionResult GetToy(int id)
        {
            var toy = _toyService.GetToyById(id);
            if (toy == null)
            {
                return NotFound();
            }
            return Ok(toy);
        }

        // POST: api/toys
        [HttpPost]
        [Authorize(Roles = "Admin")]
        public IActionResult CreateToy([FromBody] CreateToyDTO dto)
        {
            if (dto == null || string.IsNullOrWhiteSpace(dto.Name) || dto.Price <= 0)
            {
                return BadRequest("Некорректные данные игрушки");
            }

            var created = _toyService.CreateToy(dto);         
            return CreatedAtAction(nameof(GetToy), new { id = created.Id }, created);
        }

        // PUT: api/toys/5
        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult UpdateToy(int id, [FromBody] UpdateToyDTO dto)
        {
            var existing = _toyService.GetToyById(id);
            if (existing == null)
            {
                return NotFound();
            }

            _toyService.UpdateToy(id, dto);     // ← нужно реализовать этот метод в сервисе!
            return NoContent();
        }

        // DELETE: api/toys/5
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public IActionResult DeleteToy(int id)
        {
            var toy = _toyService.GetToyById(id);
            if (toy == null)
            {
                return NotFound();
            }

            _toyService.DeleteToy(id);          // ← нужно реализовать в сервисе
            return NoContent();
        }
    }
}