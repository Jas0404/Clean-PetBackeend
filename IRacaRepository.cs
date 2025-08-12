using apiCleanPet.Models;

namespace apiCleanPet.Repositories.IRepositories
{
    public interface IRacaRepository
    {
        Task<List<Raca>> GetAllAsync();
        Task<List<Raca>> GetPorAnimalAsync(int animalId);
        Task<Raca?> GetByIdAsync(int id);
        Task CriarAsync(Raca raca);
        Task<bool> AtualizarAsync(Raca raca);
        Task<bool> ExcluirAsync(int id);
    }
}
