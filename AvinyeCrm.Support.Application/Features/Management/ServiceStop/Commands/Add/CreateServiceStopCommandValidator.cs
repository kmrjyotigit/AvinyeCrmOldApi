using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Management.ServiceStop.Commands.Add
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
