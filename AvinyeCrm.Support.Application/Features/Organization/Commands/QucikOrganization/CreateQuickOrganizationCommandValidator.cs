using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.QucikOrganization
{
    public class CreateQuickOrganizationCommandValidator : AbstractValidator<CreateQuickOrganizationCommand>
    {
        public CreateQuickOrganizationCommandValidator()
        {
            RuleFor(x => x.PrimaryMobileNo)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.OrganizationName)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


           

        }
    }
}
