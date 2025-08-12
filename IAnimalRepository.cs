using apiCleanPet.Models;

namespace apiCleanPet.Repositories.IRepositories
{
    public interface IAnimalRepository
    {
        Task<List<Animal>> GetAllAsync();
        Task<Animal?> GetByIdAsync(int id);
        Task CriarAsync(Animal animal);
        Task<bool> AtualizarAsync(Animal animal);
        Task<bool> ExcluirAsync(int id);
    }
}
