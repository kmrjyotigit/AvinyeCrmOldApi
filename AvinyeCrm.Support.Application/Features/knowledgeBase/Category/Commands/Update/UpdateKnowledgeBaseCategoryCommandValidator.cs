using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Update
{
    public class UpdateKnowledgeBaseCategoryCommandValidator : AbstractValidator<UpdateKnowledgeBaseCategoryCommand>
    {
        public UpdateKnowledgeBaseCategoryCommandValidator()
        {
            RuleFor(x => x.KnowledgeBaseCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
            RuleFor(x => x.KnowledgeBaseCategory)
               .NotEmpty()
               .NotNull().WithMessage("{PropertyName} is required");


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
