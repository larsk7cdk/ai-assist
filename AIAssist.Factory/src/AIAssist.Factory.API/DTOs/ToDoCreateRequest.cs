namespace AIAssist.Factory.API.DTOs;

public class ToDoCreateRequest
{
    // Navn på To-Do emnet
    public required string Name { get; init; }

    // Valgfri beskrivelse af To-Do emnet
    public required string Description { get; init; }

    // Se Status enum
    public Status Status { get; init; }
}