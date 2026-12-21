using FluentValidation;
using GetInLineSchool.DTOs.Request;

namespace GetInLineSchool.Validators
{
    public class PassQueueValidator : AbstractValidator<PassQueueRequest>
    {
        public PassQueueValidator()
        {
            RuleFor(p => p.IDQueue).GreaterThan(0).WithMessage("ID of queue has to be at least 1.");
        }
    }
}
