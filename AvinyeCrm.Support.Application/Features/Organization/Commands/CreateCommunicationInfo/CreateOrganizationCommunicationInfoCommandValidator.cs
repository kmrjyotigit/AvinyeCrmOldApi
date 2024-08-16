using AvinyeCrm.Support.Application.Features.Contact.Commands.CreateCommunicationInfo;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Organization.Commands.CreateCommunicationInfo
{
    public class CreateOrganizationCommunicationInfoCommandValidator : AbstractValidator<CreateContactCommunicationInfoCommand>
    {
        public CreateOrganizationCommunicationInfoCommandValidator()
        {
            RuleFor(x => x.CommunicationType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.CommunicationDetail)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");
        }
    }
}
