using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Delete
{
    public class DeleteCommunicationCommandValidator : AbstractValidator<DeleteCommunicationCommand>
    {
        public DeleteCommunicationCommandValidator()
        {
            RuleFor(x => x.ContactBookDetailId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");

        }
    }
}
