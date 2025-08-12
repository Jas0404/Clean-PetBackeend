using apiCleanPet.Models;
using apiCleanPet.Repositories.IRepositories;
using Microsoft.EntityFrameworkCore;

namespace apiCleanPet.Repositories
{
    public class RacaRepository : IRacaRepository
    {
        private readonly AppDbContext _context;

        public RacaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Raca>> GetAllAsync()
        {
            return await _context.Racas
                .Include(r => r.Animal)
                .ToListAsync();
        }

        public async Task<List<Raca>> GetPorAnimalAsync(int animalId)
        {
            return await _context.Racas
                .Where(r => r.AnimalId == animalId)
                .ToListAsync();
        }

        public async Task<Raca?> GetByIdAsync(int id)
        {
            return await _context.Racas
                .Include(r => r.Animal)
                .FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task CriarAsync(Raca raca)
        {
            _context.Racas.Add(raca);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> AtualizarAsync(Raca raca)
        {
            _context.Racas.Update(raca);
            return await _context.SaveChangesAsync() > 0;
        }

        public async Task<bool> ExcluirAsync(int id)
        {
            var raca = await GetByIdAsync(id);
            if (raca == null) return false;

            _context.Racas.Remove(raca);
            return await _context.SaveChangesAsync() > 0;
        }
    }
}
