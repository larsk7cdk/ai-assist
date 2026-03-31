using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoReadDetailsRequestService(ILogger<ToDoReadDetailsRequestService> logger) : IRequestHandler<ToDoModel, ToDoModel>
{
    public async Task<ToDoModel> InvokeAsync(ToDoModel model, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Read details for ToDo with ID: {Id}", model.Id);

        return await Task.FromResult(new ToDoModel());
    }
}