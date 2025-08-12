using apiCleanPet.Models;

namespace apiCleanPet.Repositories
{
    public interface ISubCategoriaRepository
    {
        Task<IEnumerable<SubCategoria>> ListarAsync();
        Task<SubCategoria?> BuscarPorIdAsync(int id);
        Task CadastrarAsync(SubCategoria subCategoria);
        Task AtualizarAsync(SubCategoria subCategoria);
        Task DeletarAsync(int id);
    }
}
