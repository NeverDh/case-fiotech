using FioTech.Entities;

public interface IMovimentoRepository
{
    Task<MovimentoEstoque> RegistrarMovimentoAsync(MovimentoEstoque movimento, int quantidadeOperacao, TipoMovimentoEnum tipo);
}
