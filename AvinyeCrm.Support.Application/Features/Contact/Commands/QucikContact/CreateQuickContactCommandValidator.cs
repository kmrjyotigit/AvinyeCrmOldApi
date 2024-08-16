using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact
{
    public class CreateQuickContactCommandValidator : AbstractValidator<CreateQuickContactCommand>
    {
        public CreateQuickContactCommandValidator()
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
