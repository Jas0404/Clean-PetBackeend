using Microsoft.AspNetCore.Mvc;
using SeuNamespace.Models;
using SeuNamespace.Services;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SeuNamespace.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CategoriaComplementarController : ControllerBase
    {
        private readonly ICategoriaComplementarService _service;

        public CategoriaComplementarController(ICategoriaComplementarService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<CategoriaComplementar>>> GetAll()
        {
            var categorias = await _service.GetAllAsync();
            return Ok(categorias);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<CategoriaComplementar>> GetById(int id)
        {
            var categoria = await _service.GetByIdAsync(id);
            if (categoria == null)
                return NotFound();

            return Ok(categoria);
        }

        [HttpPost]
        public async Task<ActionResult> Create([FromBody] CategoriaComplementar categoriaComplementar)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            await _service.AddAsync(categoriaComplementar);

            return CreatedAtAction(nameof(GetById), new { id = categoriaComplementar.Id }, categoriaComplementar);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Update(int id, [FromBody] CategoriaComplementar categoriaComplementar)
        {

            // Verificar se o ID da URL corresponde ao ID da entidade
            if (id != categoriaComplementar.Id)
            {
                return BadRequest("Id mismatch");
            }

            // Verificar se a categoria com o ID informado existe no banco de dados
            var exists = await _service.GetByIdAsync(id);
            if (exists == null)
            {
                return NotFound();
            }

            // Atualizar os dados da categoria
            await _service.UpdateAsync(categoriaComplementar);

            // Retornar um código de status 204 (No Content), que indica que a atualização foi bem-sucedida
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var exists = await _service.GetByIdAsync(id);
            if (exists == null)
                return NotFound();

            await _service.DeleteAsync(id);

            return NoContent();
        }
    }
}
