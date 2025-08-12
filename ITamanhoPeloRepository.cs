using apiCleanPet.Models;

namespace apiCleanPet.Repository.Interfaces
{
    public interface ITamanhoPeloRepository
    {
        Task<IEnumerable<TamanhoPelo>> GetAll();
        Task<TamanhoPelo?> GetById(int id);
        Task Criar(TamanhoPelo tamanho);
        Task<bool> Atualizar(TamanhoPelo tamanho);
        Task<bool> Excluir(int id);
    }
}
