using apiCleanPet.Models;

namespace apiCleanPet.Service.Interfaces
{
    public interface IAnimalService
    {
        Task<List<Animal>> GetAll();
        Task<Animal?> GetById(int id);
        Task CriarAsync(Animal animal);
        Task<bool> Atualizar(Animal animal);
        Task<bool> Excluir(int id);
    }
}
