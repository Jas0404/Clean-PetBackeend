using Microsoft.EntityFrameworkCore;

namespace apiCleanPet.Repositories
{
    public class SubCategoriaRepository : ISubCategoriaRepository
    {
        private readonly AppDbContext _context;

        public SubCategoriaRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<SubCategoria>> ListarAsync()
        {
            return await _context.SubCategoria.ToListAsync();
        }

        public async Task<SubCategoria?> BuscarPorIdAsync(int id)
        {
            return await _context.SubCategoria.FindAsync(id);
        }

        public async Task CadastrarAsync(SubCategoria subCategoria)
        {
            _context.SubCategoria.Add(subCategoria);
            await _context.SaveChangesAsync();
        }

        public async Task AtualizarAsync(SubCategoria subCategoria)
        {
            _context.SubCategoria.Update(subCategoria);
            await _context.SaveChangesAsync();
        }

        public async Task DeletarAsync(int id)
        {
            var subCategoria = await BuscarPorIdAsync(id);
            if (subCategoria != null)
            {
                _context.SubCategoria.Remove(subCategoria);
                await _context.SaveChangesAsync();
            }
        }
    }
}
