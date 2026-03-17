using ControlHouseholdExpenses.Application.DTOs.People;
using ControlHouseholdExpenses.Application.DTOs.Transaction;
using FluentValidation;

namespace ControlHouseholdExpenses.API.Validators.Transaction
{
    public class CreatePeopleDtoValidator : AbstractValidator<CreatePeopleDto>
    {
        public CreatePeopleDtoValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("O nome é obrigatória.")
                .MaximumLength(200).WithMessage("O nome deve ter no máximo 200 caracteres.");

            RuleFor(x => x.Age)
                .GreaterThan(0).WithMessage("A idade deve ser maior que zero.");
        }
    }
}