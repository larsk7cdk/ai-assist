using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoReadDetailsRequestService(ILogger<ToDoReadDetailsRequestService> logger) : IRequestHandler<int, ToDoModel>
{
    public async Task<ToDoModel> InvokeAsync(int id, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Read details for ToDo with ID: {Id}", id);

        return await Task.FromResult(new ToDoModel
        {
            Name = "",
            Description = "",
            Status = ""
        });
    }
}