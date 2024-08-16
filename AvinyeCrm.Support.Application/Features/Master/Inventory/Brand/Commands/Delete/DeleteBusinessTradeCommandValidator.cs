using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Delete
{
    public class DeleteBusinessTradeCommandValidator : AbstractValidator<DeleteBusinessTradeCommand>
    {
        public DeleteBusinessTradeCommandValidator()
        {
            RuleFor(x => x.BusinessTradeId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
