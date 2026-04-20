using FluentValidation;

namespace InnoclinicService.Application.UseCases.Specializations.Commands.CreateSpecialization;

public class CreateSpecializationCommandValidator : AbstractValidator<CreateSpecializationCommand>
{
    public CreateSpecializationCommandValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Name should not be empty.")
            .MaximumLength(350).WithMessage("First name must not exceed 350 symbols.");
    }
}
