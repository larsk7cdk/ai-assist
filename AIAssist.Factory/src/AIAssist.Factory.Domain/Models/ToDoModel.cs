using AIAssist.Shared.Domain.Models;

namespace AIAssist.Factory.Domain.Models;

public class ToDoModel : BaseModel
{
    // Navn på To-Do emnet
    public required string Name { get; init; }

    // Valgfri beskrivelse af To-Do emnet
    public required string Description { get; init; }

    // Se Status enum
    public required string Status { get; init; }
}