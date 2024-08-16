using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Create
{
    public class CreateCommunicationCommandValidator : AbstractValidator<CreateCommunicationCommand>
    {
        public CreateCommunicationCommandValidator()
        {
            RuleFor(x => x.CommunicationType)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
                //.Length(2, 10).WithMessage("{PropertyName} is between 2 and 10");

            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
