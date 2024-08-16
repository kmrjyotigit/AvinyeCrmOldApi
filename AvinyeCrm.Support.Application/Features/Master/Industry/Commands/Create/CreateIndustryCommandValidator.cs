using AvinyeCrm.Support.Application.Features.Master.BusinessTrade.Commands.Create;
using AvinyeCrm.Support.Application.Features.Utility.Commands.Industry;
using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.Master.Industry.Commands.Create
{
    public class CreateIndustryCommandValidator : AbstractValidator<CreateIndustryCommand>
    {
        public CreateIndustryCommandValidator()
        {
            RuleFor(x => x.Industry)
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
