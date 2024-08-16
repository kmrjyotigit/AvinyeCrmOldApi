using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.communication.Commands.Update
{
    public class UpdateCommunicationCommandValidator : AbstractValidator<UpdateCommunicationCommand>
    {
        public UpdateCommunicationCommandValidator()
        {
            RuleFor(x => x.CommunicationDetail)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.ContactBookDetailId)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
