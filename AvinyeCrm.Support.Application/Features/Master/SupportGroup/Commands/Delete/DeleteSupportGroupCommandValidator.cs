using AvinyeCrm.Crm.Application.Features.Master.SupportCategory.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Delete
{
    public class DeleteSupportGroupCommandValidator : AbstractValidator<DeleteSupportGroupCommand>
    {
        public DeleteSupportGroupCommandValidator()
        {
            RuleFor(x => x.supportGroupId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
