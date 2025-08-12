using apiCleanPet.Models;
using apiCleanPet.Repositories.IRepositories;
using apiCleanPet.Service.Interfaces;

namespace apiCleanPet.Service
{
    public class RacaService : IRacaService
    {
        private readonly IRacaRepository _repository;

        public RacaService(IRacaRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Raca>> GetAll() => await _repository.GetAllAsync();

        public async Task<List<Raca>> GetPorAnimal(int animalId)
            => await _repository.GetPorAnimalAsync(animalId);

        public async Task<Raca?> GetById(int id) => await _repository.GetByIdAsync(id);

        public async Task CriarAsync(Raca raca)
        {
            await _repository.CriarAsync(raca);
        }

        public async Task<bool> Atualizar(Raca raca) => await _repository.AtualizarAsync(raca);

        public async Task<bool> Excluir(int id) => await _repository.ExcluirAsync(id);
    }
}
