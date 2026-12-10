namespace Nexus.Core.Models;

public abstract record NexusOption<T>
{
    private NexusOption(){}

    public record Some(T value) : NexusOption<T>;
    public record None : NexusOption<T>
    {
        public static None Instance => new();
    };

    public bool IsNone => this is None;

    public T Value => this is Some(var val)
        ? val
        : throw new InvalidOperationException();
    
    public static implicit operator NexusOption<T>(T value) => new Some(value);
}
