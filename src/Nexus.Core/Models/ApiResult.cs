namespace Nexus.Core.Models;

public union ApiResult<T>(
    ApiResult<T>.NoContent,
    ApiResult<T>.Ok,
    ApiResult<T>.Created,
    ApiResult<T>.Accepted
)
{
    public record NoContent;
    public record Ok(T Value);
    public record Created(string Location, T? Value);
    public record Accepted(string Location, T? Value);
}