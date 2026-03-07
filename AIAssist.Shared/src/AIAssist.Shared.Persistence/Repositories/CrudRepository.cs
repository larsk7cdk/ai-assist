using AIAssist.Shared.Application.Exceptions;
using AIAssist.Shared.Application.Interfaces;
using AIAssist.Shared.Domain.Models;
using AIAssist.Shared.Persistence.Entities;
using AIAssist.Shared.Persistence.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace AIAssist.Shared.Persistence.Repositories;

public class CrudRepository<TContext, TModel, TEntity>(TContext context, IEntityMapper<TModel, TEntity> mapper)
    : ICrudRepository<TModel>
    where TContext : DbContext
    where TModel : BaseModel
    where TEntity : BaseEntity
{
    /// <summary>
    /// Creates a new entity.
    /// </summary>
    /// <param name="model">The Model to be mapped to an entity and created</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Created entity identifier.</returns>
    public async Task<int> CreateAsync(TModel model, CancellationToken cancellationToken = default)
    {
        // Map the model to an entity
        var entity = mapper.MapToEntity(model);

        // Add the entity to the context and save changes
        await context.AddAsync(entity, cancellationToken);
        await context.SaveChangesAsync(cancellationToken);

        return entity.Id;
    }

    /// <summary>
    /// Updates an existing entity.
    /// </summary>
    /// <param name="model">The Model to be mapped to an entity and updated</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// /// <returns>Updated entity identifier.</returns>
    public async Task<int> UpdateAsync(TModel model, CancellationToken cancellationToken = default)
    {
        // Query the entity from the database
        var entity = await GetEntityAsync(model.Id, cancellationToken);

        // Map the model to the existing entity
        var toEntity = mapper.MapToEntity(model, entity);

        context.Entry(toEntity).State = EntityState.Modified;
        await context.SaveChangesAsync(cancellationToken);

        return toEntity.Id;
    }

    /// <summary>
    /// Deletes an entity.
    /// </summary>
    /// <param name="model">The Model to be mapped to an entity and deleted</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    public async Task DeleteAsync(TModel model, CancellationToken cancellationToken = default)
    {
        // Query the entity from the database
        var entity = await GetEntityAsync(model.Id, cancellationToken);

        // Remove the entity from the context and save changes
        context.Remove(entity);
        await context.SaveChangesAsync(cancellationToken);
    }

    /// <summary>
    /// Gets all entities and mappe to models as a read-only list.
    /// </summary>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Read-only list of all models.</returns>
    public async Task<IReadOnlyList<TModel>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        // Query all entities from the database
        var entities = await context
            .Set<TEntity>()
            .AsNoTracking()
            .ToListAsync(cancellationToken);

        var models = entities.Select(mapper.MapToModel).ToList();

        return models;
    }

    /// <summary>
    /// Gets an entity by its identifier.
    /// </summary>
    /// <param name="id">Entity identifier.</param>
    /// <param name="cancellationToken">Cancellation token.</param>
    /// <returns>Entity if found, null otherwise.</returns>
    public async Task<TModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        // Query the entity from the database
        var entity = await GetEntityAsync(id, cancellationToken);

        // Map entity to model if found else throw not found exception
        return entity != null
            ? mapper.MapToModel(entity)
            : throw new NotFoundException(typeof(TModel).Name, id);
    }

    // Helper method to retrieve an entity by ID and throw NotFoundException if it doesn't exist
    private async Task<TEntity> GetEntityAsync(int id, CancellationToken cancellationToken = default)
    {
        // Query the entity from the database
        var entity = await context
            .Set<TEntity>()
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        // Check if entity exists
        return entity ?? throw new NotFoundException(typeof(TEntity).Name, id);
    }
}