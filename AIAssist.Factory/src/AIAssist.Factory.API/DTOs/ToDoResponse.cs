namespace AIAssist.Factory.API.DTOs;

public class ToDoResponse
{
    /// <summary>
    /// Unik identifikator
    /// </summary>
    public int? Id { get; init; }

    /// <summary>
    /// Navn på To-Do emnet
    /// </summary>
    public required string Name { get; init; }

    /// <summary>
    /// Valgfri beskrivelse af To-Do emnet
    /// </summary>
    public required string Description { get; init; }

    /// <summary>
    /// Se Status enum
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Dato for oprettelse
    /// </summary>
    public required DateTime DateCreated { get; init; }

    /// <summary>
    /// Dato for sidste ændring
    /// </summary>
    public required DateTime DateModified { get; init; }
}