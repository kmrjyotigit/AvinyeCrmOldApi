
using AvinyeCrm.Support.Application.Features.Master.SupportCategory.Commands.Update;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportCategory.Commands.Update
{
    public class UpdateSupportCategoryCommandValidator : AbstractValidator<UpdateSupportCategoryCommand>
    {
        public UpdateSupportCategoryCommandValidator()
        {
            RuleFor(x => x.supportCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.SupportCategory)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
