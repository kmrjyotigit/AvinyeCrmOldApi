using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.ContactGroup.Commands.Delete
{
    public class DeleteContactGroupCommandValidator : AbstractValidator<DeleteContactGroupCommand>
    {
        public DeleteContactGroupCommandValidator()
        {
            RuleFor(x => x.ContactGroupId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
