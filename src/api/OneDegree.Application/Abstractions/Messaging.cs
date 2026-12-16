using OneDegree.Domain.Common;

namespace OneDegree.Application.Abstractions;

// A small, explicit CQRS seam. We deliberately do not use a mediator library:
// handlers are plain classes resolved from DI, which keeps call stacks easy to follow.

/// <summary>A request that changes state.</summary>
public interface ICommand<TResponse>;

/// <summary>A request that only reads state.</summary>
public interface IQuery<TResponse>;

public interface ICommandHandler<in TCommand, TResponse>
    where TCommand : ICommand<TResponse>
{
    Task<Result<TResponse>> Handle(TCommand command, CancellationToken cancellationToken);
}

public interface IQueryHandler<in TQuery, TResponse>
    where TQuery : IQuery<TResponse>
{
    Task<Result<TResponse>> Handle(TQuery query, CancellationToken cancellationToken);
}
