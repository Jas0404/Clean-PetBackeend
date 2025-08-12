using SeuNamespace.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SeuNamespace.Repositories
{
    public interface ICategoriaComplementarRepository
    {
        Task<IEnumerable<CategoriaComplementar>> GetAllAsync();
        Task<CategoriaComplementar> GetByIdAsync(int id);
        Task AddAsync(CategoriaComplementar categoriaComplementar);
        Task UpdateAsync(CategoriaComplementar categoriaComplementar);
        Task DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
    }
}
