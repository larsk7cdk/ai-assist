using AIAssist.Factory.Domain.Models;
using AIAssist.Shared.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace AIAssist.Factory.Application.Services.ToDo;

public class ToDoReadAllRequestService(
    ICrudRepository<ToDoModel> crudRepository,
    ILogger<ToDoReadAllRequestService> logger) : IRequestHandler<ToDoAllRequestModel, IReadOnlyList<ToDoModel>>
{
    public async Task<IReadOnlyList<ToDoModel>> InvokeAsync(ToDoAllRequestModel request, CancellationToken cancellationToken = default)
    {
        logger.LogInformation("Read all ToDos");


        var result = await crudRepository.GetAllAsync(cancellationToken);

        var models = result.Select(x => new ToDoModel
        {
            Id = x.Id,
            Name = x.Name,
            Description = x.Description,
            Status = x.Status,
            DateCreated = x.DateCreated,
            DateModified = x.DateModified
        }).ToList();

        return models;
    }
}