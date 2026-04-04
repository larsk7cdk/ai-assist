using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoUpdateRequestService(
    ICrudRepository<ToDoModel> crudRepository,
    ILogger<ToDoUpdateRequestService> logger) : IRequestHandler<ToDoRequestModel, int>
{
    public async Task<int> InvokeAsync(ToDoRequestModel request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Update ToDo with Name: {ToDoName}", request.Name);

        var model = new ToDoModel
        {
            Id = request.Id,
            Name = request.Name!,
            Description = request.Description!,
            Status = request.Status!
        };

        var result = await crudRepository.UpdateAsync(model, cancellationToken);

        return result;
    }
}