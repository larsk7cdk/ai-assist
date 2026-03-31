using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoCreateRequestService(ILogger<ToDoCreateRequestService> logger) : IRequestHandler<ToDoModel, int>
{
    public Task<int> InvokeAsync(ToDoModel model, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Creating new ToDo with Name: {ToDoName}", model.Name);

        return Task.FromResult(model.Id);
    }
}