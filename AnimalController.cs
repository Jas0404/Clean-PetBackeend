using apiCleanPet.Models;
using apiCleanPet.Service.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace apiCleanPet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnimalController : ControllerBase
    {
        private readonly IAnimalService _service;

        public AnimalController(IAnimalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Animal>>> Get()
        {
            var animais = await _service.GetAll();
            return Ok(animais);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<Animal>> Get(int id)
        {
            var animal = await _service.GetById(id);
            if (animal == null)
                return NotFound();

            return Ok(animal);
        }

        [HttpPost]
        public async Task<ActionResult> Post([FromBody] Animal animal)
        {
            await _service.CriarAsync(animal);
            return CreatedAtAction(nameof(Get), new { id = animal.Id }, animal);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] Animal animal)
        {
            if (id != animal.Id)
                return BadRequest();

            var atualizado = await _service.Atualizar(animal);
            return atualizado ? NoContent() : NotFound();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var removido = await _service.Excluir(id);
            return removido ? NoContent() : NotFound();
        }
    }
}
