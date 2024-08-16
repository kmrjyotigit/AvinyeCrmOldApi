using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationType.Commands.Create
{
    public class CreateOrganizationTypeCommandValidator : AbstractValidator<CreateOrganizationTypeCommand>
    {
        public CreateOrganizationTypeCommandValidator()
        {
            RuleFor(x => x.OrganizationType)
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
