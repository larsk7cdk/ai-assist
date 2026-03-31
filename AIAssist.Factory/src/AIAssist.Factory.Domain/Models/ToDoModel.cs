using AIAssist.Shared.Domain.Models;

namespace AIAssist.Factory.Domain.Models;

public class ToDoModel : BaseModel
{
    // Navn på To-Do emnet
    public string? Name { get; init; }

    // Valgfri beskrivelse af To-Do emnet
    public string? Description { get; init; }

    // Se Status enum
    public string? Status { get; init; }
}