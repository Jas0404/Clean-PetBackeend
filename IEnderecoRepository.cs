using apiCleanPet.Models.apiCleanPet.Models;

namespace apiCleanPet.Repositories.IRepositories
{
    public interface IEnderecoRepository
    {
        Task<IEnumerable<Endereco>> ObterTodosAsync();
        Task<Endereco?> ObterPorIdAsync(int id);
        Task AdicionarAsync(Endereco endereco);
        Task AtualizarAsync(Endereco endereco);
        Task RemoverAsync(int id);
    }
}
