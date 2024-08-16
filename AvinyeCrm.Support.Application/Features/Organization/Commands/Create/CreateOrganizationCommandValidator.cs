using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.Create
{
    public class CreateOrganizationCommandValidator : AbstractValidator<CreateOrganizationCommand>
    {
        public CreateOrganizationCommandValidator()
        {
            RuleFor(x => x.PrimaryMobileNo)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            //RuleFor(x => x.organizationPrimaryContactPerson)
            //   .NotEmpty()
            //   .NotNull().WithMessage("{PropertyName} is required");




        }
    }
}
