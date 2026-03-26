using FluentValidation;

namespace AIAssist.Factory.API.DTOs;

public class ToDoCreateRequestValidator : AbstractValidator<ToDoCreateRequest>
{
    public ToDoCreateRequestValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Navn må ikke være tomt.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Beskrivelse må ikke være tom.");

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}