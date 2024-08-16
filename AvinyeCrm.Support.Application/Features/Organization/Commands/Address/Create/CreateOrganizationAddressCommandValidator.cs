using AvinyeCrm.Support.Application.Features.Contact.Commands.Address.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.Address.Create
{
    public class CreateOrganizationAddressCommandValidator : AbstractValidator<CreateOrganizationAddressCommand>
    {
        public CreateOrganizationAddressCommandValidator()
        {
            RuleFor(x => x.OrganizationId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");




           

        }
    }
}
