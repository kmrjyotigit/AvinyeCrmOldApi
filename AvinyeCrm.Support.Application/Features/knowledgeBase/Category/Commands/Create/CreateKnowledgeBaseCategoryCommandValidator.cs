using AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Create;
using FluentValidation;

namespace AvinyeCrm.Crm.Application.Features.knowledgeBase.Category.Commands.Create
{
    public class CreateknowledgeBaseCategoryCommandValidator : AbstractValidator<CreateknowledgeBaseCategoryCommand>
    {
        public CreateknowledgeBaseCategoryCommandValidator()
        {
            RuleFor(x => x.KnowledgeBaseCategory)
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
