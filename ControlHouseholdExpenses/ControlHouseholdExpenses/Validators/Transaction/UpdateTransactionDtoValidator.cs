using ControlHouseholdExpenses.Application.DTOs.Transaction;
using FluentValidation;

namespace ControlHouseholdExpenses.API.Validators.Transaction
{
    public class UpdateTransactionDtoValidator : AbstractValidator<UpdateTransactionDto>
    {
        public UpdateTransactionDtoValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("A descrição é obrigatória.")
                .MaximumLength(400).WithMessage("A descrição deve ter no máximo 400 caracteres.");

            RuleFor(x => x.Value)
                .GreaterThan(0).WithMessage("O valor deve ser maior que zero.");

            RuleFor(x => x.CategoryId)
                .GreaterThan(0).WithMessage("A categoria é obrigatória.");

            RuleFor(x => x.PeopleId)
                .GreaterThan(0).WithMessage("A pessoa é obrigatória.");
        }
    }
}