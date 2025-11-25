using AutoMapper;
using FioTech.Entities;
using FioTech.DTOs;

namespace FioTech.Services;
public class MovimentoService : IMovimentoService
{
    private readonly IMovimentoRepository _movRepo;
    private readonly IMapper _mapper;

    public MovimentoService(IMovimentoRepository movRepo, IMapper mapper)
    {
        _movRepo = movRepo;
        _mapper = mapper;
    }

    public async Task<MovimentoDto?> RegisterAsync(MovimentoCreateDto dto)
    {
        if (dto.Quantidade <= 0)
            throw new InvalidOperationException("Quantidade deve ser maior que zero.");

        // Criar entidade
        var movimento = _mapper.Map<MovimentoEstoque>(dto);

        var result = await _movRepo.RegistrarMovimentoAsync(
            movimento,
            dto.Quantidade,
            dto.Tipo
        );

        return _mapper.Map<MovimentoDto>(result);
    }

}
