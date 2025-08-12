using CadastroPetAPI.Models;
using CadastroPetAPI.Repositories;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace CadastroPetAPI.Services
{
    public class PetService : IPetService
    {
        private readonly IPetRepository _petRepository;

        public PetService(IPetRepository petRepository)
        {
            _petRepository = petRepository;
        }

        public async Task CadastrarPetAsync(Pet pet)
        {
            await _petRepository.CadastrarPetAsync(pet);
        }

        public async Task<IEnumerable<Pet>> ObterPetsAsync()
        {
            return await _petRepository.ObterPetsAsync();
        }

        // Novo método para buscar pets por usuário
        public async Task<IEnumerable<Pet>> ObterPetsPorUsuarioAsync(string userId)
        {
            return await _petRepository.ObterPetsPorUsuarioAsync(userId);
        }
    }
}
