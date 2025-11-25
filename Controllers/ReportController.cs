using Microsoft.AspNetCore.Mvc;
using FioTech.DTOs;

namespace FioTech.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase
{
    private readonly IReportService _service;

    public ReportController(IReportService service)
    {
        _service = service;
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> LowStock([FromQuery] int threshold = 5)
    {
        return Ok(await _service.LowStock(threshold));
    }

    /// <summary>
    /// Registra um novo movimento de estoque.
    /// </summary>
    /// <param name="tipoMovimento">1 para entrada, 2 para saida e deixar vazio para trazer todos os tipos.</param>
    [HttpGet("movimentacoes")]
    public async Task<IActionResult> Saidas([FromQuery] DateTime from, [FromQuery] DateTime to, [FromQuery] TipoMovimentoEnum? tipo = null)
    {
        return Ok(await _service.GetMovimentosByPeriodAsync(from, to, tipo));
    }
}