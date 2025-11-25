namespace FioTech.DTOs;
public class MovimentoCreateDto
{
    public int ProdutoId { get; set; }
    public int Quantidade { get; set; } // > 0
    public TipoMovimentoEnum Tipo { get; set; } // Saida/Entrada
    public string Observacao { get; set; }
}
