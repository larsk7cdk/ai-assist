using AIAssist.Shared.Domain.Models;

namespace AIAssist.Shared.Application.Interfaces;

public interface ICrudRepository<TModel>
    where TModel : BaseModel
{
    Task<int> CreateAsync(TModel model, CancellationToken cancellationToken = default);
    Task<int> UpdateAsync(TModel model, CancellationToken cancellationToken = default);
    Task DeleteAsync(TModel model, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<TModel>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<TModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
}