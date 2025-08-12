using apiCleanPet.Models;
using apiCleanPet.Services;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Threading.Tasks;

namespace apiCleanPet.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class FavoritoController : ControllerBase
    {
        private readonly IFavoritoService _favoritoService;

        public FavoritoController(IFavoritoService favoritoService)
        {
            _favoritoService = favoritoService;
        }

        [HttpGet("{usuarioId}")]
        public async Task<IActionResult> GetFavoritos(int usuarioId)
        {
            var favoritosIds = await _favoritoService.GetFavoritosIdsAsync(usuarioId);
            return Ok(favoritosIds);
        }

        [HttpGet("produtos/{usuarioId}")]
        public async Task<IActionResult> GetProdutosFavoritos(int usuarioId)
        {
            var produtos = await _favoritoService.GetProdutosFavoritosAsync(usuarioId);
            if (produtos == null || !produtos.Any())
                return NotFound("Nenhum produto favorito encontrado.");

            return Ok(produtos);
        }

        [HttpPost]
        public async Task<IActionResult> AddFavorito([FromBody] FavoritoRequest request)
        {
            var added = await _favoritoService.AddFavoritoAsync(request.UsuarioId, request.ProdutoId);
            if (!added)
                return BadRequest("Produto já está nos favoritos.");

            return Ok();
        }

        [HttpDelete]
        public async Task<IActionResult> RemoveFavorito([FromBody] FavoritoRequest request)
        {
            await _favoritoService.RemoveFavoritoAsync(request.UsuarioId, request.ProdutoId);
            return Ok();
        }
    }

    public class FavoritoRequest
    {
        public int UsuarioId { get; set; }
        public int ProdutoId { get; set; }
    }
}
