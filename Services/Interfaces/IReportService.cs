using FioTech.DTOs;
using FioTech.Entities;

public interface IReportService
{
    Task<IEnumerable<LowStockDto>> LowStock(int threshold);
    Task<IEnumerable<MovimentoDto>> GetMovimentosByPeriodAsync(
    DateTime from, 
    DateTime to, 
    TipoMovimentoEnum? tipo = null);
}
