using apiCleanPet.Models;

namespace apiCleanPet.Services
{
    public interface ISubCategoriaService
    {
        Task<IEnumerable<SubCategoria>> ListarAsync();
        Task<SubCategoria?> BuscarPorIdAsync(int id);
        Task CadastrarAsync(SubCategoria subCategoria);
        Task AtualizarAsync(SubCategoria subCategoria);
        Task DeletarAsync(int id);
    }
}
