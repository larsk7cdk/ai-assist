using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoDeleteRequestService(ILogger<ToDoDeleteRequestService> logger) : IRequestHandler<int>
{
    public async Task InvokeAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Delete ToDo with ID: {Id}",id);
    }
}