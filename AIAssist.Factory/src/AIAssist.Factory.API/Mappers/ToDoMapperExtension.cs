using AIAssist.Factory.API.DTOs;
using AIAssist.Factory.Domain.Models;

namespace AIAssist.Factory.API.Mappers;

public static class ToDoMapperExtension
{
    public static ToDoRequestModel ToModel(this ToDoCreateRequest request) => new()
    {
        Name = request.Name,
        Description = request.Description,
        Status = request.Status.ToString()
    };

    public static ToDoRequestModel ToModel(this ToDoUpdateRequest request) => new()
    {
        Id = request.Id,
        Name = request.Name,
        Description = request.Description,
        Status = request.Status.ToString()
    };

    public static ToDoResponse ToResponse(this ToDoModel model) => new()
    {
        Id = model.Id,
        Name = model.Name,
        Description = model.Description,
        Status = model.Status,
        DateCreated = model.DateCreated,
        DateModified = model.DateModified
    };
}