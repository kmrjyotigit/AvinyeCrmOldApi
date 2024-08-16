using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Update
{
    public class UpdateLeadTypeCommandValidator : AbstractValidator<UpdateLeadTypeCommand>
    {
        public UpdateLeadTypeCommandValidator()
        {
            RuleFor(x => x.LeadType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.LeadTypeId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
