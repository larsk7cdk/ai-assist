namespace AIAssist.Factory.Domain.Models;

public class ToDoRequestModel
{
    // Unik identifier for et To-Do emne
    public int Id { get; init; }

    // Navn på To-Do emnet
    public string? Name { get; init; }

    // Valgfri beskrivelse af To-Do emnet
    public string? Description { get; init; }

    // Se Status enum
    public string? Status { get; init; }
}