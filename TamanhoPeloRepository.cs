using apiCleanPet.Models;
using apiCleanPet.Repository.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace apiCleanPet.Repository
{
    public class TamanhoPeloRepository : ITamanhoPeloRepository
    {
        private readonly AppDbContext _context;

        public TamanhoPeloRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<TamanhoPelo>> GetAll()
        {
            return await _context.TamanhoPelo.ToListAsync();
        }

        public async Task<TamanhoPelo?> GetById(int id)
        {
            return await _context.TamanhoPelo.FindAsync(id);
        }

        public async Task Criar(TamanhoPelo tamanho)
        {
            _context.TamanhoPelo.Add(tamanho);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> Atualizar(TamanhoPelo tamanho)
        {
            var existente = await _context.TamanhoPelo.FindAsync(tamanho.Id);
            if (existente == null) return false;

            existente.Nome = tamanho.Nome;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> Excluir(int id)
        {
            var existente = await _context.TamanhoPelo.FindAsync(id);
            if (existente == null) return false;

            _context.TamanhoPelo.Remove(existente);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
