using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Management.ServiceSpam.Commands.Add
{
    public class CreateServiceSpamCommandValidator : AbstractValidator<CreateServiceSpamCommand>
    {
        public CreateServiceSpamCommandValidator()
        {
            RuleFor(x => x.MobileNo)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");



        }
    }
}
