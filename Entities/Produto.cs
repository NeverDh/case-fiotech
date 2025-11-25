namespace FioTech.Entities;

public class Produto
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string Descricao { get; set; } = string.Empty;
    public decimal Preco { get; set; }
    public int Quantidade { get; set; }            // estoque atual
    public DateTime DataCriacao { get; set; } = DateTime.UtcNow;

    // Otimistic concurrency token
    public byte[]? RowVersion { get; set; }

    // Navegação
    public ICollection<MovimentoEstoque> Movimentos { get; set; } = new List<MovimentoEstoque>();
}
