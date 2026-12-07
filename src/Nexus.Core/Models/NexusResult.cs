namespace Nexus.Core.Models;

public abstract record NexusResult<TValue, TError>
    where TError: NexusError
{
    private NexusResult(){}
    public record Success(TValue value) : NexusResult<TValue, TError>;
    public record Failure(TError error) : NexusResult<TValue, TError>;

    public bool IsFailure => this is Failure;

    public TValue Value => this is Success(var value)
        ? value
        : throw new InvalidOperationException("Expected a `Success` result");
    public TError Error => this is Failure(var error)
        ? error
        : throw new InvalidOperationException("Expected a `Failure` result");
    
    public static implicit operator NexusResult<TValue, TError>(TValue value) => new Success(value);
    public static implicit operator NexusResult<TValue, TError>(TError error) => new Failure(error);
}