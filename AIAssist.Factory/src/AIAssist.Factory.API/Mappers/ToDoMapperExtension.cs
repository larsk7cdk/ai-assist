using AIAssist.Factory.API.DTOs;
using AIAssist.Factory.Domain.Models;

namespace AIAssist.Factory.API.Mappers;

public static class ToDoMapperExtension
{
    public static ToDoModel ToModel(this ToDoCreateRequest request)
    {
        return new ToDoModel
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status.ToString()
        };
    }

    public static ToDoModel ToModel(this ToDoUpdateRequest request)
    {
        return new ToDoModel
        {
            Id = request.Id,
            Name = request.Name,
            Description = request.Description,
            Status = request.Status.ToString()
        };
    }

    public static ToDoModel ToModel(this ToDoDeleteRequest request)
    {
        return new ToDoModel
        {
            Id = request.Id,
        };
    }
}