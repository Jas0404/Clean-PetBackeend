using CadastroPetAPI.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CadastroPetAPI.Services
{
    public interface IPetService
    {
        Task CadastrarPetAsync(Pet pet);

        Task<IEnumerable<Pet>> ObterPetsAsync();

        // Novo método para obter pets por usuário
        Task<IEnumerable<Pet>> ObterPetsPorUsuarioAsync(string userId);
    }
}
