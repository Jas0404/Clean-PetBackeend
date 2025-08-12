using apiCleanPet.Models;
using apiCleanPet.Repositories;

namespace apiCleanPet.Services
{
    public class SubCategoriaService : ISubCategoriaService
    {
        private readonly ISubCategoriaRepository _repository;

        public SubCategoriaService(ISubCategoriaRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<SubCategoria>> ListarAsync()
        {
            return await _repository.ListarAsync();
        }

        public async Task<SubCategoria?> BuscarPorIdAsync(int id)
        {
            return await _repository.BuscarPorIdAsync(id);
        }

        public async Task CadastrarAsync(SubCategoria subCategoria)
        {
            await _repository.CadastrarAsync(subCategoria);
        }

        public async Task AtualizarAsync(SubCategoria subCategoria)
        {
            await _repository.AtualizarAsync(subCategoria);
        }

        public async Task DeletarAsync(int id)
        {
            await _repository.DeletarAsync(id);
        }
    }
}
