using FioTech.Entities;

public interface IProdutoRepository
{
    Task<Produto> AddAsync(Produto produto);
    Task<Produto?> GetByIdAsync(int id);
    Task<IEnumerable<Produto>> GetAllAsync();
    Task UpdateAsync(Produto produto);
    Task DeleteAsync(Produto produto);
    Task<bool> ExistsByNameAsync(string nome);
    Task<IEnumerable<Produto>> GetLowStockAsync(int threshold = 5);
}
