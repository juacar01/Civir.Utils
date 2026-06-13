namespace Civir.Utils.Cqrs;

public interface IRequest : IBaseRequest { }

public interface IRequest<out TResponse> : IBaseRequest { }

public interface IBaseRequest { }