using apiCleanPet.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace apiCleanPet.Services
{
    public interface IFavoritoService
    {
        Task<IEnumerable<int>> GetFavoritosIdsAsync(int usuarioId);
        Task<List<Produto>> GetProdutosFavoritosAsync(int usuarioId);
        Task<bool> AddFavoritoAsync(int usuarioId, int produtoId);
        Task RemoveFavoritoAsync(int usuarioId, int produtoId);
    }
}
