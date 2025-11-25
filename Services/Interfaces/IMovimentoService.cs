using FioTech.DTOs;

public interface IMovimentoService
{
    Task<MovimentoDto?> RegisterAsync(MovimentoCreateDto dto);
    
}