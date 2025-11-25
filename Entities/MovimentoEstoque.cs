namespace FioTech.Entities;


public class MovimentoEstoque
{
    public int Id { get; set; }
    public int ProdutoId { get; set; }
    public Produto? Produto { get; set; }

    public TipoMovimentoEnum Tipo { get; set; }    // Entrada/Saida
    public int Quantidade { get; set; }        // sempre positivo no registro
    public string Observacao { get; set; } = string.Empty;
    public DateTime Data { get; set; } = DateTime.UtcNow;
}
