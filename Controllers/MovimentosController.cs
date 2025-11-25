using Microsoft.AspNetCore.Mvc;
using FioTech.DTOs;

namespace FioTech.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MovimentosController : ControllerBase
{
    private readonly IMovimentoService _service;
    public MovimentosController(IMovimentoService service) => _service = service;

    [HttpPost]
    public async Task<IActionResult> Register(MovimentoCreateDto dto)
    {
        var mov = await _service.RegisterAsync(dto);
        return CreatedAtAction(nameof(Register), mov);
    }
}

