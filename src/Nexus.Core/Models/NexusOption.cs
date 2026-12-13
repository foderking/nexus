namespace Nexus.Core.Models;

public sealed record Some<T>(T value);
public sealed record None
{
    public static readonly None Instance = new();
};
public union NexusOption<T>(Some<T>, None)
{

    public bool IsNone => this is None;

    public T Val => this is Some<T>(var val)
        ? val
        : throw new InvalidOperationException();
    
    public static implicit operator NexusOption<T>(T value) => new Some<T>(value);
}
