using AIAssist.Factory.Domain.Models;
using AIAssist.Factory.Persistence.Entities;
using AIAssist.Shared.Persistence.Interfaces;

namespace AIAssist.Factory.Persistence.Mappers;

public class ToDoMapper : IEntityMapper<ToDoModel, ToDoEntity>
{
    public ToDoEntity MapToEntity(ToDoModel model) => new()
    {
        Name = model.Name,
        Description = model.Description,
        Status = model.Status
    };

    public ToDoEntity MapToEntity(ToDoModel model, ToDoEntity entity) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Description = model.Description,
        Status = model.Status
    };

    public ToDoModel MapToModel(ToDoEntity entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        Description = entity.Description,
        Status = entity.Status,
        DateCreated = entity.DateCreated,
        DateModified = entity.DateModified
    };
}