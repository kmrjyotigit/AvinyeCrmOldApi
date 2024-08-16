using AvinyeCrm.Crm.Domain.Entites;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportType.Commands.Create
{
    public class CreateSupportGroupCommandValidator : AbstractValidator<CrmMstSupportTypeEntity>
    {
        public CreateSupportGroupCommandValidator()
        {
            RuleFor(x => x.supportType)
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
