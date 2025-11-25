using Microsoft.EntityFrameworkCore;
using FioTech.Data;
using FioTech.Entities;


namespace FioTech.Repositories;
public class ProdutoRepository : IProdutoRepository
{
    private readonly AppDbContext _db;
    public ProdutoRepository(AppDbContext db) => _db = db;

    public async Task<Produto> AddAsync(Produto produto)
    {
        _db.Produtos.Add(produto);
        await _db.SaveChangesAsync();
        return produto;
    }

    public async Task<Produto?> GetByIdAsync(int id)
        => await _db.Produtos.FindAsync(id);

    public async Task<IEnumerable<Produto>> GetAllAsync()
        => await _db.Produtos.AsNoTracking().ToListAsync();

    public async Task UpdateAsync(Produto produto)
    {
        _db.Produtos.Update(produto);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Produto produto)
    {
        _db.Produtos.Remove(produto);
        await _db.SaveChangesAsync();
    }

    public async Task<bool> ExistsByNameAsync(string nome)
        => await _db.Produtos.AnyAsync(p => p.Nome == nome);

    public async Task<IEnumerable<Produto>> GetLowStockAsync(int threshold = 5)
        => await _db.Produtos.Where(p => p.Quantidade < threshold).AsNoTracking().ToListAsync();
}
