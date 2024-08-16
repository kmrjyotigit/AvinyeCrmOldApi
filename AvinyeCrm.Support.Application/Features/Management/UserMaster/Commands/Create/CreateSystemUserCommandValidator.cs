using AvinyeCrm.Support.Application.Features.Management.UserMaster.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Management.UserMaster.Commands.Create
{
    public class CreateSystemUserCommandValidator : AbstractValidator<CreateSystemUserCommand>
    {
        public CreateSystemUserCommandValidator()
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
