namespace Nexus.Core.Models;

public sealed record Success<T>(T value);
public sealed record Failure<E>(E error) where E: NexusError;
public union NexusResult<TValue, TError>(Success<TValue>, Failure<TError>) where TError: NexusError
{
    public bool IsFailure => this is Failure<TError>;

    public TValue Val => this is Success<TValue>(var value)
        ? value
        : throw new InvalidOperationException("Expected a `Success` result");
    
    public TError Error => this is Failure<TError>(var error)
        ? error
        : throw new InvalidOperationException("Expected a `Failure` result");
    
    public static implicit operator NexusResult<TValue, TError>(TValue value) => new Success<TValue>(value);
    public static implicit operator NexusResult<TValue, TError>(TError error) => new Failure<TError>(error);
}