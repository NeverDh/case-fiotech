using FioTech.Entities;

public interface IReportRepository
{
    Task<IEnumerable<MovimentoEstoque>> GetMovimentosByPeriodAsync(
    DateTime from, 
    DateTime to, 
    TipoMovimentoEnum? tipo = null);
    Task<IEnumerable<Produto>> GetLowStockAsync(int threshold);
}
