namespace FioTech.DTOs;
public class ProdutoCreateDto
{
    public string Nome { get; set; }
    public string Descricao { get; set; } 
    public decimal Preco { get; set; }
    public int QuantidadeInicial { get; set; } // regra: > 0
}