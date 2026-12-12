namespace Nexus.Core.Models;

public union NexusOption<T>(NexusOption<T>.Some, NexusOption<T>.None)
{
    public record Some(T value);
    public record None
    {
        public static None Instance => new();
    };

    public bool IsNone => this is None;

    public T Val => this is Some(var val)
        ? val
        : throw new InvalidOperationException();
    
    public static implicit operator NexusOption<T>(T value) => new Some(value);
}
