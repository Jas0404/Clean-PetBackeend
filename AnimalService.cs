using apiCleanPet.Models;
using apiCleanPet.Repositories.IRepositories;
using apiCleanPet.Service.Interfaces;

namespace apiCleanPet.Service
{
    public class AnimalService : IAnimalService
    {
        private readonly IAnimalRepository _repository;

        public AnimalService(IAnimalRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<Animal>> GetAll() => await _repository.GetAllAsync();

        public async Task<Animal?> GetById(int id) => await _repository.GetByIdAsync(id);

        public async Task CriarAsync(Animal animal)
        {
            await _repository.CriarAsync(animal);
        }

        public async Task<bool> Atualizar(Animal animal) => await _repository.AtualizarAsync(animal);

        public async Task<bool> Excluir(int id) => await _repository.ExcluirAsync(id);
    }
}
