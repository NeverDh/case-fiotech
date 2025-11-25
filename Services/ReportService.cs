using AutoMapper;
using FioTech.DTOs;
using FioTech.Entities;

namespace FioTech.Services;
public class ReportService : IReportService
{
    private readonly IReportRepository _repo;
    private readonly IMapper _mapper;

    public ReportService(IReportRepository repo, IMapper mapper)
    {
        _repo = repo;
        _mapper = mapper;
    }

    public async Task<IEnumerable<LowStockDto>> LowStock(int threshold)
    {
        var data = await _repo.GetLowStockAsync(threshold);
        return _mapper.Map<IEnumerable<LowStockDto>>(data);
    }

    public async Task<IEnumerable<MovimentoDto>> GetMovimentosByPeriodAsync(DateTime from, DateTime to, TipoMovimentoEnum? tipo = null)
    {
        var data =  await _repo.GetMovimentosByPeriodAsync(from, to, tipo );
        return _mapper.Map<IEnumerable<MovimentoDto>>(data);
    }
}
