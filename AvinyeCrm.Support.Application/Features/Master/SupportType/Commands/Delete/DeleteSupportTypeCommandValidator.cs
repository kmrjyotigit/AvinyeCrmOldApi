using AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Delete
{
    public class DeleteSupportTypeCommandValidator : AbstractValidator<DeleteSupportTypeCommand>
    {
        public DeleteSupportTypeCommandValidator()
        {
            RuleFor(x => x.supportTypeGlobalId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
