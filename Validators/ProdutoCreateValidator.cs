using FluentValidation;
using FioTech.DTOs;

namespace FioTech.Validators;

public class ProdutoCreateValidator : AbstractValidator<ProdutoCreateDto>
{
    public ProdutoCreateValidator()
    {
        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("Nome é obrigatório.")
            .MaximumLength(100);

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("Preço deve ser maior que zero.");

        RuleFor(x => x.QuantidadeInicial)
            .GreaterThan(0).WithMessage("Quantidade inicial deve ser maior que zero.");
    }
}
