using FluentValidation.Results;

namespace AvinyeCrm.Support.Application.Shared.Exceptions
{
    public class ValidationErrorException() : Exception("One or more validations occured")
    {
        public List<string> Errors { get; set; } = new();

        public ValidationErrorException(List<ValidationFailure> failures) : this()
        {
            foreach (var failure in failures)
            {
                Errors.Add(failure.ErrorMessage);
            }
        }
    }
}
