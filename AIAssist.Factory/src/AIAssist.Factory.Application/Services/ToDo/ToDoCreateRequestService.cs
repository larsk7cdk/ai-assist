using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoCreateRequestService(
    ICrudRepository<ToDoModel> crudRepository,
    ILogger<ToDoCreateRequestService> logger) : IRequestHandler<ToDoRequestModel, int>
{
    public async Task<int> InvokeAsync(ToDoRequestModel request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating new ToDo with Name: {ToDoName}", request.Name);

        var model = new ToDoModel
        {
            Name = request.Name!,
            Description = request.Description!,
            Status = request.Status!
        };

        var result = await crudRepository.CreateAsync(model, cancellationToken);

        return result;
    }
}