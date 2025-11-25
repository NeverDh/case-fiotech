using FioTech.DTOs;

public interface IProdutoService
{
    Task<ProdutoDto> CreateAsync(ProdutoCreateDto dto);
    Task<IEnumerable<ProdutoDto>> GetAllAsync();
    Task<ProdutoDto?> GetByIdAsync(int id);
    Task<ProdutoDto?> UpdateAsync(int id, ProdutoUpdateDto dto);
    Task<bool> DeleteAsync(int id);
}
