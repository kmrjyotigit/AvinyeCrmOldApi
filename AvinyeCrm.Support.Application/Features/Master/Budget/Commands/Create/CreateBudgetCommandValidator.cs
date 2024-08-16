using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Budget.Commands.Create
{
    public class CreateBudgetCommandValidator : AbstractValidator<CreateBudgetCommand>
    {
        public CreateBudgetCommandValidator()
        {
            RuleFor(x => x.BudgetMaximum)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.BudgetMaximum)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");

        }
    }
}
