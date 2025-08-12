using apiCleanPet.Models;

namespace apiCleanPet.Service.Interfaces
{
    public interface ITamanhoPeloService
    {
        Task<IEnumerable<TamanhoPelo>> GetAll();
        Task<TamanhoPelo?> GetById(int id);
        Task CriarAsync(TamanhoPelo tamanho);
        Task<bool> Atualizar(TamanhoPelo tamanho);
        Task<bool> Excluir(int id);
    }
}
