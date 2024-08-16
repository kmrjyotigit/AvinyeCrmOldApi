using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.LogOut
{
    public class CreateLogOutCommandValidator : AbstractValidator<CreateSystemUserCommand>
    {
        public CreateLogOutCommandValidator()
        {
            RuleFor(x => x.MobileNo)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

            RuleFor(x => x.FirstName)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");

        }
    }
}
