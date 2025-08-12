using SeuNamespace.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SeuNamespace.Services
{
    public interface ICategoriaComplementarService
    {
        Task<IEnumerable<CategoriaComplementar>> GetAllAsync();
        Task<CategoriaComplementar> GetByIdAsync(int id);
        Task AddAsync(CategoriaComplementar categoriaComplementar);
        Task UpdateAsync(CategoriaComplementar categoriaComplementar);
        Task DeleteAsync(int id);
    }
}
