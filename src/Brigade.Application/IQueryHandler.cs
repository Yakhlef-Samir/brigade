namespace Brigade.Application;

/// <summary>A query reads state and never changes it. One handler per query.</summary>
public interface IQueryHandler<in TQuery, TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken ct);
}
