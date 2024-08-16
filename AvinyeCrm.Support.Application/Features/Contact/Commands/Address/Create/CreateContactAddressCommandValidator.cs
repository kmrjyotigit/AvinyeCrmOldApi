using AvinyeCrm.Support.Application.Features.Contact.Commands.JobExperience.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.Address.Create
{
    public class CreateContactAddressCommandValidator : AbstractValidator<CreateContactAddressCommand>
    {
        public CreateContactAddressCommandValidator()
        {
            RuleFor(x => x.ContactPersonId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");




           

        }
    }
}
