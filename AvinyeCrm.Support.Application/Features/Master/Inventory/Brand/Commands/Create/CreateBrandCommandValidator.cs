using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create
{
    public class CreateBusinessTradeCommandValidator : AbstractValidator<CreateBusinessTradeCommand>
    {
        public CreateBusinessTradeCommandValidator()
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
