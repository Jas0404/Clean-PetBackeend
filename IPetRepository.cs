using CadastroPetAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CadastroPetAPI.Repositories
{
    public interface IPetRepository
    {
        Task CadastrarPetAsync(Pet pet);

        Task<IEnumerable<Pet>> ObterPetsAsync();

        Task<IEnumerable<Pet>> ObterPetsPorUsuarioAsync(string userId);
    }
}
