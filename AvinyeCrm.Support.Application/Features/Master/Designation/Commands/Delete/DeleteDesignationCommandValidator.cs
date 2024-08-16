using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Delete;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Delete
{
    public class DeleteDesignationCommandValidator : AbstractValidator<DeleteDesignationCommand>
    {
        public DeleteDesignationCommandValidator()
        {
            RuleFor(x => x.DesignationId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
