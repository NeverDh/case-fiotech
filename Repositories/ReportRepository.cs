using Microsoft.EntityFrameworkCore;
using FioTech.Data;
using FioTech.Entities;
using FioTech.DTOs;


namespace FioTech.Repositories;

public class ReportRepository : IReportRepository
{
    private readonly AppDbContext _db;

    public ReportRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IEnumerable<Produto>> GetLowStockAsync(int threshold)
    {
        return await _db.Produtos
            .Where(p => p.Quantidade < threshold)
            .ToListAsync();
    }

    public async Task<IEnumerable<MovimentoEstoque>> GetMovimentosByPeriodAsync(
    DateTime from, 
    DateTime to, 
    TipoMovimentoEnum? tipo = null)
    {
        return await _db.Movimentos
            .Include(m => m.Produto)
            .Where(m => (!tipo.HasValue || m.Tipo == tipo.Value) &&  // se tipo não for enviado, pega todos
                        m.Data.Date >= from.Date &&
                        m.Data.Date <= to.Date)
            .ToListAsync();
    }
}
