using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoDeleteRequestService(
    ICrudRepository<ToDoModel> crudRepository,
    ILogger<ToDoDeleteRequestService> logger) : IRequestHandler<int>
{
    public async Task InvokeAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Delete ToDo with ID: {Id}", id);

        var model = new ToDoModel
        {
            Id = id,
            Name = string.Empty,
            Description = string.Empty,
            Status = string.Empty
        };

        await crudRepository.DeleteAsync(model, cancellationToken);
    }
}