using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoUpdateRequestService(ILogger<ToDoUpdateRequestService> logger) : IRequestHandler<ToDoRequestModel, int>
{
    public async Task<int> InvokeAsync(ToDoRequestModel model, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Update ToDo with Name: {ToDoName}", model.Name);

        return await Task.FromResult(model.Id);
    }
}