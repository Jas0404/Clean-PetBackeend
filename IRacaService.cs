using apiCleanPet.Models;

namespace apiCleanPet.Service.Interfaces
{
    public interface IRacaService
    {
        Task<List<Raca>> GetAll();
        Task<List<Raca>> GetPorAnimal(int animalId);
        Task<Raca?> GetById(int id);
        Task CriarAsync(Raca raca);
        Task<bool> Atualizar(Raca raca);
        Task<bool> Excluir(int id);
    }
}
