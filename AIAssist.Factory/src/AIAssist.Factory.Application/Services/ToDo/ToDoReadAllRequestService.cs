using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoReadAllRequestService(ILogger<ToDoReadAllRequestService> logger) : IRequestHandler<ToDoAllRequestModel, IReadOnlyList<ToDoModel>>
{
    public async Task<IReadOnlyList<ToDoModel>> InvokeAsync(ToDoAllRequestModel model, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Read all ToDos");

        return await Task.FromResult(new List<ToDoModel>());
    }
}