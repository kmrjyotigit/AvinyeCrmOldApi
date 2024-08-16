using AvinyeCrm.Support.Application.Features.Master.Department.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Designation.Commands.Update
{
    public class UpdateDesignationCommandValidator : AbstractValidator<UpdateDesignationCommand>
    {
        public UpdateDesignationCommandValidator()
        {
            RuleFor(x => x.Designation)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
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
