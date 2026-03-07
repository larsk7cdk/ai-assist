namespace AIAssist.Shared.Domain.Models;

public abstract class BaseModel
{
    public int Id { get; init; }

    public DateTime DateCreated { get; set; }

    public DateTime DateModified { get; set; }
}