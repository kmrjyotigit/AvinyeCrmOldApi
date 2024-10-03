using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.PrioritySupport.Commands.Delete
{
    public class DeletePrioritySupportCommandValidator : AbstractValidator<DeleteBusinessTradeCommand>
    {
        public DeletePrioritySupportCommandValidator()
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
