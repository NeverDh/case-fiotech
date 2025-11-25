using FioTech.Entities;
using Microsoft.EntityFrameworkCore;

namespace FioTech.Data;
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Produto> Produtos { get; set; } = null!;
    public DbSet<MovimentoEstoque> Movimentos { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Produto>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Nome).IsRequired();
            b.Property(x => x.Preco).HasColumnType("decimal(18,2)");
            b.Property(x => x.Quantidade).IsRequired();
            b.Property(x => x.RowVersion).IsRowVersion(); // concurrency token
            b.HasMany(p => p.Movimentos).WithOne(m => m.Produto).HasForeignKey(m => m.ProdutoId);
            b.HasIndex(p => p.Nome);
        });

        modelBuilder.Entity<MovimentoEstoque>(b =>
        {
            b.HasKey(x => x.Id);
            b.Property(x => x.Quantidade).IsRequired();
            b.Property(x => x.Tipo).IsRequired();
            b.Property(x => x.Data).IsRequired();
            b.HasIndex(m => m.Data);
        });
    }
}
