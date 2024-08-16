using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.CreateCommunicationInfo
{
    public class CreateContactCommunicationInfoCommandValidator : AbstractValidator<CreateContactCommunicationInfoCommand>
    {
        public CreateContactCommunicationInfoCommandValidator()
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
