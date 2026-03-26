using FluentValidation;

namespace AIAssist.Factory.API.DTOs;

public class ToDoDeleteRequestValidator : AbstractValidator<ToDoDeleteRequest>
{
    public ToDoDeleteRequestValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty().WithMessage("Id må ikke være tomt.");
    }
}