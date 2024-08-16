using FluentValidation;

namespace AvinyeCrm.Support.Application.Features.knowledgeBase.Category.Commands.Delete
{
    public class DeleteKnowledgeBaseCategoryCommandValidator : AbstractValidator<DeleteKnowledgeBaseCategoryCommand>
    {
        public DeleteKnowledgeBaseCategoryCommandValidator()
        {
            RuleFor(x => x.KnowledgeBaseCategoryId)
                .NotEmpty()
                .NotNull().WithMessage("{PropertyName} is required");
          


            //RuleFor(x => x.ProductRate)
            //    .NotEmpty()
            //    .NotNull().WithMessage("{PropertyName} is required")
            //    .LessThan(500);

        }
    }
}
