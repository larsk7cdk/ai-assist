using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoDeleteRequestService(ILogger<ToDoDeleteRequestService> logger) : IRequestHandler<ToDoModel>
{
    public async Task InvokeAsync(ToDoModel model, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Delete ToDo with ID: {Id}", model.Id);
    }
}