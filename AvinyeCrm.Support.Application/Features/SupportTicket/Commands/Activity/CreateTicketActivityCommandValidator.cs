
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.SupportTicket.Commands.Activity
{
    public class CreateTicketActivityCommandValidator : AbstractValidator<CreateTicketActivityCommand>
    {
        public CreateTicketActivityCommandValidator()
        {
            RuleFor(x => x.TicketId)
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
