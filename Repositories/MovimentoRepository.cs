using Microsoft.EntityFrameworkCore;
using FioTech.Data;
using FioTech.Entities;

namespace FioTech.Repositories;

public class MovimentoRepository : IMovimentoRepository
{
    private readonly AppDbContext _db;

    public MovimentoRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task<MovimentoEstoque> RegistrarMovimentoAsync(
        MovimentoEstoque movimento,
        int quantidadeOperacao,
        TipoMovimentoEnum tipo)
    {
        // Carregar produto com tracking
        var produto = await _db.Produtos.FirstOrDefaultAsync(p => p.Id == movimento.ProdutoId);

        if (produto == null)
            throw new Exception("Produto não encontrado");

        // Regras de estoque aqui também (repository pode validar integridade)
        if (tipo == TipoMovimentoEnum.Saida && produto.Quantidade < quantidadeOperacao)
            throw new Exception("Estoque insuficiente");

        await using var tx = await _db.Database.BeginTransactionAsync();

        try
        {
            // Atualizar estoque
            if (tipo == TipoMovimentoEnum.Saida)
                produto.Quantidade -= quantidadeOperacao;
            else
                produto.Quantidade += quantidadeOperacao;

            _db.Produtos.Update(produto);
            await _db.SaveChangesAsync();

            // Registrar movimento
            movimento.Data = DateTime.UtcNow;

            _db.Movimentos.Add(movimento);
            await _db.SaveChangesAsync();

            await tx.CommitAsync();
            return movimento;
        }
        catch
        {
            await tx.RollbackAsync();
            throw;
        }
    }

}
