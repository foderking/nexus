namespace Nexus.Core.Models;

public abstract record ApiResult<T>
{
    private ApiResult(){}
    public record NoContent: ApiResult<T>;
    public record Ok(T Value): ApiResult<T>;
    public record Created(string Location, T? Value): ApiResult<T>;
    public record Accepted(string Location, T? Value): ApiResult<T>;
}