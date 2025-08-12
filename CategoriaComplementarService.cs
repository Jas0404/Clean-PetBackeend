using SeuNamespace.Models;
using SeuNamespace.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SeuNamespace.Services
{
    public class CategoriaComplementarService : ICategoriaComplementarService
    {
        private readonly ICategoriaComplementarRepository _repository;

        public CategoriaComplementarService(ICategoriaComplementarRepository repository)
        {
            _repository = repository;
        }

        public async Task AddAsync(CategoriaComplementar categoriaComplementar)
        {
            // Aqui você pode adicionar regras de negócio antes de salvar
            await _repository.AddAsync(categoriaComplementar);
        }

        public async Task DeleteAsync(int id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<IEnumerable<CategoriaComplementar>> GetAllAsync()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<CategoriaComplementar> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task UpdateAsync(CategoriaComplementar categoriaComplementar)
        {
            await _repository.UpdateAsync(categoriaComplementar);
        }
    }
}
