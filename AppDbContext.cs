using apiCleanPet.Models;
using CadastroPetAPI.Models;
using Microsoft.EntityFrameworkCore;
using SeuNamespace.Models;

namespace apiCleanPet
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Produto> Produtos { get; set; }
        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Pet> Pets { get; set; }
        public DbSet<CarrinhoItem> CarrinhoItens { get; set; }
        public DbSet<Servico> Servicos { get; set; }
        public DbSet<Agendamento> Agendamentos { get; set; }
        public DbSet<StatusAgendamento> StatusAgendamentos { get; set; }
        public DbSet<AgendamentoServico> AgendamentoServicos { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<Animal> Animais { get; set; }
        public DbSet<Raca> Racas { get; set; }
        public DbSet<TamanhoPelo> TamanhoPelo { get; set; }
        public DbSet<CategoriaComplementar> CategoriasComplementares { get; set; }
        public DbSet<SubCategoria> SubCategoria { get; set; }
    }
}
