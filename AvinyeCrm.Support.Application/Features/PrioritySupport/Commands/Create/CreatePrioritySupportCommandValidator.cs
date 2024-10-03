using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Create
{
    public class CreatePrioritySupportCommandValidator : AbstractValidator<CreateBusinessTradeCommand>
    {
        public CreatePrioritySupportCommandValidator()
        {
            RuleFor(x => x.BusinessTrade)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
                //.Length(2, 10).WithMessage("{PropertyName} is between 2 and 10");

            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
