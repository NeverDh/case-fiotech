namespace FioTech.DTOs;
public class MovimentoPeriodoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public string ProdutoNome { get; set; }
    public int Quantidade { get; set; }
    public DateTime Data { get; set; }
}
