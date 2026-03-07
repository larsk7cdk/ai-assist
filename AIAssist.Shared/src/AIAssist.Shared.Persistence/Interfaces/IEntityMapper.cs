using AIAssist.Shared.Domain.Models;
using AIAssist.Shared.Persistence.Entities;

namespace AIAssist.Shared.Persistence.Interfaces;

public interface IEntityMapper<TModel, TEntity>
    where TModel : BaseModel
    where TEntity : BaseEntity
{
    TEntity MapToEntity(TModel model);

    TEntity MapToEntity(TModel model, TEntity entity);

    TModel MapToModel(TEntity entity);
}