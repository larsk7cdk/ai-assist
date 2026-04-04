using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoReadDetailsRequestService(
    ICrudRepository<ToDoModel> crudRepository,
    ILogger<ToDoReadDetailsRequestService> logger) : IRequestHandler<int, ToDoModel>
{
    public async Task<ToDoModel> InvokeAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Read details for ToDo with ID: {Id}", id);

        var result = await crudRepository.GetByIdAsync(id, cancellationToken);

        if (result == null)
            return new ToDoModel
            {
                Id = id,
                Name = string.Empty,
                Description = string.Empty,
                Status = string.Empty
            };

        var model = new ToDoModel
        {
            Id = result.Id,
            Description = result.Description,
            Name = result.Name,
            Status = result.Status,
            DateCreated = result.DateCreated,
            DateModified = result.DateModified
        };

        return model;
    }
}