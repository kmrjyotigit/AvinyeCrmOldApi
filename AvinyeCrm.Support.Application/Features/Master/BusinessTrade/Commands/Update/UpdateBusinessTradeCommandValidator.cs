using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Update
{
    public class UpdateBusinessTradeCommandValidator : AbstractValidator<UpdateBusinessTradeCommand>
    {
        public UpdateBusinessTradeCommandValidator()
        {
            RuleFor(x => x.BusinessTrade)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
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
