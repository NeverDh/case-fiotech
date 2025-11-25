namespace FioTech.DTOs;
public class MovimentoDto
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public TipoMovimentoEnum Tipo { get; set; }
    public int Quantidade { get; set; }
    public string Observacao { get; set; }
    public DateTime Data { get; set; }
}
