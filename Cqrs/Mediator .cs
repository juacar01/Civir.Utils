namespace Civir.Utils.Cqrs;

public class Mediator : IMediator
{
    private readonly IServiceProvider _provider;

    public Mediator(IServiceProvider provider)
    {
        _provider = provider;
    }

    public async Task<TResponse> Send<TResponse>(IRequest<TResponse> request, CancellationToken cancellationToken = default)
    {
        var handler = _provider.GetService(typeof(IRequestHandler<,>).MakeGenericType(request.GetType(), typeof(TResponse))) as IRequestHandler<IRequest<TResponse>, TResponse>;
        if (handler == null)
            throw new InvalidOperationException($"No handler found for request of type {request.GetType()}");

        return await handler.Handle(request, cancellationToken);
    }

    public async Task Send<TRequest>(TRequest request, CancellationToken cancellationToken = default) where TRequest : IRequest
    {
        var handler = _provider.GetService(typeof(IRequestHandler<>).MakeGenericType(request.GetType())) as IRequestHandler<IRequest>;
        if (handler == null)
            throw new InvalidOperationException($"No handler found for request of type {request.GetType()}");

        await handler.Handle(request, cancellationToken);
    }

    public async Task<object?> Send(object request, CancellationToken cancellationToken = default)
    {
        var requestType = request.GetType();
        var responseType = typeof(object);

        var handlerType = typeof(IRequestHandler<,>).MakeGenericType(requestType, responseType);
        var handler = _provider.GetService(handlerType) as IRequestHandler<IRequest<object>, object>;

        if (handler == null)
            throw new InvalidOperationException($"No handler found for request of type {requestType}");

        return await handler.Handle((IRequest<object>)request, cancellationToken);
    }
}