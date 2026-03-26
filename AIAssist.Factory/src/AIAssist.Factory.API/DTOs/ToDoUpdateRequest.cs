namespace AIAssist.Factory.API.DTOs;

public class ToDoUpdateRequest
{
    // Unik identifikator
    public required int Id { get; init; }

    // Navn på To-Do emnet
    public required string Name { get; init; }

    // Valgfri beskrivelse af To-Do emnet
    public required string Description { get; init; }

    // Se Status enum
    public Status Status { get; init; }
}