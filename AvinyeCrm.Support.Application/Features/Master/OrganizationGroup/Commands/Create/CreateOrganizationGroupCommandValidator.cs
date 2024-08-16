using AvinyeCrm.Support.Application.Features.Master.OrganizationCategory.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.OrganizationGroup.Commands.Create
{
    public class CreateOrganizationGroupCommandValidator : AbstractValidator<CreateOrganizationGroupCommand>
    {
        public CreateOrganizationGroupCommandValidator()
        {
            RuleFor(x => x.OrganizationGroup)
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
