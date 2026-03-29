using FluentValidation;

namespace AIAssist.Factory.API.DTOs;

public class ToDoReadAllRequestValidator : AbstractValidator<ToDoReadAllRequest>
{
    public ToDoReadAllRequestValidator()
    {
    }
}