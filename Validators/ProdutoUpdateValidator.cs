using FluentValidation;
using FioTech.DTOs;

namespace FioTech.Validators;

public class ProdutoUpdateValidator : AbstractValidator<ProdutoUpdateDto>
{
    public ProdutoUpdateValidator()
    {

        RuleFor(x => x.Nome)
            .NotEmpty().WithMessage("O nome é obrigatório.")
            .MaximumLength(150);

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("O preço tem que ser maior que zero");
    }
}
