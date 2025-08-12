using apiCleanPet.Models;
using System.Collections.Generic;
using System.Threading.Tasks;
public interface IFavoritoRepository
{
    Task<IEnumerable<int>> GetFavoritosIdsByUsuarioAsync(int usuarioId);
    Task AddFavoritoAsync(Favorito favorito);
    Task RemoveFavoritoAsync(int usuarioId, int produtoId);
    Task<bool> FavoritoExists(int usuarioId, int produtoId);
}

