using Microsoft.Extensions.DependencyInjection;

namespace CraftBazar.Application.Common.Dispatchers;

public class QueryDispatcher : IQueryDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public QueryDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> SendAsync<TResponse>(
        IQuery<TResponse> query,
        CancellationToken cancellationToken = default)
    {
        var queryType = query.GetType();

        // 1. Execute validation
        var behaviourType = typeof(ValidationBehaviour<>)
            .MakeGenericType(queryType);

        dynamic behaviour = _serviceProvider.GetRequiredService(
            behaviourType);

        await behaviour.ValidateAsync(
            (dynamic)query,
            cancellationToken);

        // 2. Resolve handler
        var handlerType = typeof(IQueryHandler<,>)
            .MakeGenericType(queryType, typeof(TResponse));

        dynamic handler = _serviceProvider.GetRequiredService(
            handlerType);

        // 3. Execute handler
        return await handler.HandleAsync(
            (dynamic)query,
            cancellationToken);
    }
}