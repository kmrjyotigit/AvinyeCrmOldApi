using AvinyeCrm.Crm.Domain.Entites;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.Master.SupportGroup.Commands.Create
{
    public class CreateSupportGroupCommandValidator : AbstractValidator<CrmMstSupportGroupEntity>
    {
        public CreateSupportGroupCommandValidator()
        {
            RuleFor(x => x.supportGroup)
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
