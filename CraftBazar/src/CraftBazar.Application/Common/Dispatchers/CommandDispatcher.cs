using Microsoft.Extensions.DependencyInjection;

namespace CraftBazar.Application.Common.Dispatchers;

public class CommandDispatcher : ICommandDispatcher
{
    private readonly IServiceProvider _serviceProvider;

    public CommandDispatcher(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public async Task<TResponse> SendAsync<TResponse>(
        ICommand<TResponse> command,
        CancellationToken cancellationToken = default)
    {
        var commandType = command.GetType();

        // 1. Execute validation
        var behaviourType = typeof(ValidationBehaviour<>)
            .MakeGenericType(commandType);

        dynamic behaviour = _serviceProvider.GetRequiredService(
            behaviourType);

        await behaviour.ValidateAsync(
            (dynamic)command,
            cancellationToken);

        // 2. Resolve handler
        var handlerType = typeof(ICommandHandler<,>)
            .MakeGenericType(commandType, typeof(TResponse));

        dynamic handler = _serviceProvider.GetRequiredService(
            handlerType);

        // 3. Execute handler
        return await handler.HandleAsync(
            (dynamic)command,
            cancellationToken);
    }
}