using AvinyeCrm.Support.Application.Features.Master.LeadType.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.LeadType.Commands.Create
{
    public class CreateLeadTypeCommandValidator : AbstractValidator<CreateLeadTypeCommand>
    {
        public CreateLeadTypeCommandValidator()
        {
            RuleFor(x => x.LeadType)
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
