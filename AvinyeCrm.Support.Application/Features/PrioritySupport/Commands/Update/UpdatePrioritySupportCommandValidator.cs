using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Update
{
    public class UpdatePrioritySupportCommandValidator : AbstractValidator<UpdateBusinessTradeCommand>
    {
        public UpdatePrioritySupportCommandValidator()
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
