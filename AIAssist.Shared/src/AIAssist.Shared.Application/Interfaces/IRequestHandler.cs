namespace AIAssist.Shared.Application.Interfaces;

public interface IRequestHandler<in T> where T : class
{
    Task InvokeAsync(T model, CancellationToken cancellationToken = default);
}

public interface IRequestHandler<in TIn, TOut> where TIn : class
{
    Task<TOut> InvokeAsync(TIn model, CancellationToken cancellationToken = default);
}