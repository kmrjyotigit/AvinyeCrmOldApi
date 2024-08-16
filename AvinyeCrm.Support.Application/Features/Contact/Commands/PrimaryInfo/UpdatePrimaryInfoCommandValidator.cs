using AvinyeCrm.Support.Application.Features.Contact.Commands.QucikContact;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Contact.Commands.PrimaryInfo
{
    public class UpdateContactPrimaryInfoCommandValidator : AbstractValidator<UpdateContactPrimaryInfoCommand>
    {
        public UpdateContactPrimaryInfoCommandValidator()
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
