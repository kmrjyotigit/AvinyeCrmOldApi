using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.Create
{
    public class CreateContactCommandValidator : AbstractValidator<CreateContactCommand>
    {
        public CreateContactCommandValidator()
        {
            RuleFor(x => x.PrimaryMobileNo)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.FirstName)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


           

        }
    }
}
