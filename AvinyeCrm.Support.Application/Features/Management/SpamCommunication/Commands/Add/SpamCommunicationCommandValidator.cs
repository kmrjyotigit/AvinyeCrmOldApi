using AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Management.SpamCommunication.Commands.Add
{
    public class CreateServiceStopCommandValidator : AbstractValidator<CreateServiceStopCommand>
    {
        public CreateServiceStopCommandValidator()
        {
            RuleFor(x => x.OrganizationId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");



        }
    }
}
