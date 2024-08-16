using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.LeadSource.Commands.Create
{
    public class CreateLeadSourceCommandValidator : AbstractValidator<CreateLeadSourceCommand>
    {
        public CreateLeadSourceCommandValidator()
        {
            RuleFor(x => x.LeadSource)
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
