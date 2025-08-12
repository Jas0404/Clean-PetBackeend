using apiCleanPet;
using Microsoft.EntityFrameworkCore;
using SeuNamespace.Models;

namespace SeuNamespace.Repositories
{
    public class CategoriaComplementarRepository : ICategoriaComplementarRepository
    {
        private readonly AppDbContext _context;

        public CategoriaComplementarRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddAsync(CategoriaComplementar categoriaComplementar)
        {
            await _context.CategoriasComplementares.AddAsync(categoriaComplementar);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var entity = await _context.CategoriasComplementares.FindAsync(id);
            if (entity != null)
            {
                _context.CategoriasComplementares.Remove(entity);
                await _context.SaveChangesAsync();
            }
        }

        public async Task<IEnumerable<CategoriaComplementar>> GetAllAsync()
        {
            return await _context.CategoriasComplementares
                                 .Include(c => c.SubCategoria)
                                 .ToListAsync();
        }

        public async Task<CategoriaComplementar> GetByIdAsync(int id)
        {
            return await _context.CategoriasComplementares
                                 .Include(c => c.SubCategoria)
                                 .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task UpdateAsync(CategoriaComplementar categoriaComplementar)
        {
            // Verificar se a categoria existe no banco de dados
            var entity = await _context.CategoriasComplementares
                                        .FirstOrDefaultAsync(c => c.Id == categoriaComplementar.Id);

            // Se não existir, lançar uma exceção ou retornar algo (depende da sua lógica)
            if (entity == null)
                throw new KeyNotFoundException($"CategoriaComplementar com Id {categoriaComplementar.Id} não encontrada.");

            // Atualizar as propriedades da entidade, apenas as que mudaram
            entity.Nome = categoriaComplementar.Nome;
            entity.SubCategoriaId = categoriaComplementar.SubCategoriaId;

            // Marcar o estado da entidade como Modificado
            _context.Entry(entity).State = EntityState.Modified;

            // Salvar as alterações no banco de dados
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(int id)
        {
            return await _context.CategoriasComplementares.AnyAsync(c => c.Id == id);
        }
    }
}
