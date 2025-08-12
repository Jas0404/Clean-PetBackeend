using apiCleanPet.Models;
using apiCleanPet.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace apiCleanPet.Repositories
{
    public class AnimalRepository : IAnimalRepository
    {
        private readonly AppDbContext _context;

        public AnimalRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Animal>> GetAllAsync()
        {
            return await _context.Animais
                .ToListAsync();
        }

        public async Task<Animal?> GetByIdAsync(int id)
        {
            return await _context.Animais
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task CriarAsync(Animal animal)
        {
            _context.Animais.Add(animal);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtualizarAsync(Animal animal)
        {
            _context.Animais.Update(animal);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var animal = await GetByIdAsync(id);
            if (animal == null) return false;

            _context.Animais.Remove(animal);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
