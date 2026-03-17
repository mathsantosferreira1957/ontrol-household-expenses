using ControlHouseholdExpenses.Application.DTOs.Category;
using ControlHouseholdExpenses.Application.DTOs.People;
using FluentValidation;

namespace ControlHouseholdExpenses.Validators.Category
{
    public class CreateCategoryDtoValidator : AbstractValidator<CreateCategoryDto>
    {
        public CreateCategoryDtoValidator()
        {
            RuleFor(x => x.Description)
                .NotEmpty().WithMessage("A descrição é obrigatória.")
                .MaximumLength(400).WithMessage("A descrição deve ter no máximo 400 caracteres.");

        }
    }
}


