using FluentValidation;
using GetInLineSchool.DTOs.Request;

namespace GetInLineSchool.Validators
{
    public class CreateParticipantValidator:AbstractValidator<CreateParticipantRequest>
    {
        public CreateParticipantValidator()
        {
            RuleFor(p => p.Code)
                .NotEmpty().WithMessage("Code is required!");
            RuleFor(p => p.Place).GreaterThan(-1).WithMessage("Place has to be at least 0.");
        }
    }
}
