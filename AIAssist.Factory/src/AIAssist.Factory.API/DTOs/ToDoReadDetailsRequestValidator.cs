using FluentValidation;

namespace AIAssist.Factory.API.DTOs;

public class ToDoReadDetailsRequestValidator : AbstractValidator<ToDoReadDetailsRequest>
{
    public ToDoReadDetailsRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id må ikke være tomt.");
    }
}