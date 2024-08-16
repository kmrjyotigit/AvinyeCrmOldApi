using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Update
{
    public class UpdateLeadSourceCommandValidator : AbstractValidator<UpdateLeadSourceCommand>
    {
        public UpdateLeadSourceCommandValidator()
        {
            RuleFor(x => x.LeadSource)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.LeadSourceId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
