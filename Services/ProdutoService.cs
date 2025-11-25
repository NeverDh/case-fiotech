using AutoMapper;
using FioTech.Entities;
using FioTech.DTOs;

public class ProdutoService : IProdutoService
{
    private readonly IProdutoRepository _repo;
    private readonly IMapper _mapper;

    public ProdutoService(IProdutoRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<ProdutoDto> CreateAsync(ProdutoCreateDto dto)
    {

        if (await _repo.ExistsByNameAsync(dto.Nome))
            throw new InvalidOperationException("Produto com mesmo nome já existe.");

        var produto = _mapper.Map<Produto>(dto);
        var created = await _repo.AddAsync(produto);
        return _mapper.Map<ProdutoDto>(created);
    }

    public async Task<IEnumerable<ProdutoDto>> GetAllAsync()
    {
        var list = await _repo.GetAllAsync();
        return _mapper.Map<IEnumerable<ProdutoDto>>(list);
    }

    public async Task<ProdutoDto?> GetByIdAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        return p == null ? null : _mapper.Map<ProdutoDto>(p);
    }

    public async Task<ProdutoDto?> UpdateAsync(int id, ProdutoUpdateDto dto)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return null;
        p.Nome = dto.Nome;
        p.Descricao = dto.Descricao;
        p.Preco = dto.Preco;
        await _repo.UpdateAsync(p);
        return _mapper.Map<ProdutoDto>(p);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _repo.GetByIdAsync(id);
        if (p == null) return false;
        await _repo.DeleteAsync(p);
        return true;
    }
}
