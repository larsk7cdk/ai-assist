using FluentValidation;

namespace AIAssist.Factory.API.DTOs;

public class ToDoUpdateRequestValidator : AbstractValidator<ToDoUpdateRequest>
{
    public ToDoUpdateRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id må ikke være tomt.");

        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Navn må ikke være tomt.");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("Beskrivelse må ikke være tom.");

        RuleFor(x => x.Status)
            .IsInEnum();
    }
}