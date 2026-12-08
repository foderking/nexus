using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Nexus.Core.Models;

namespace Nexus.Application.Endpoints;

public static class EndpointExtension
{
    public static Results<
        NoContent,
        Ok<TResponse>,
        Created<TResponse>,
        Accepted<TResponse>,
        ProblemHttpResult
    > ToHttpResult<TResponse>(this NexusResult<ApiResult<TResponse>, ApiError> result) =>
        result switch
        {
            NexusResult<ApiResult<TResponse>, ApiError>.Success(var success) => 
                success switch
                {
                    ApiResult<TResponse>.Accepted  accepted => 
                        TypedResults.Accepted(accepted.Location, accepted.Value),
                    ApiResult<TResponse>.Created  created => 
                        TypedResults.Created(created.Location, created.Value),
                    ApiResult<TResponse>.NoContent => 
                        TypedResults.NoContent(),
                    ApiResult<TResponse>.Ok ok => 
                        TypedResults.Ok(ok.Value),
                    _ => throw new ArgumentOutOfRangeException(nameof(result))
                },
            NexusResult<ApiResult<TResponse>, ApiError>.Failure(var (statusCode, message)) => 
                TypedResults.Problem(
                    statusCode: statusCode,
                    detail: message
                ),
            _ => 
                throw new ArgumentOutOfRangeException()
        };
    
        
    public static RouteHandlerBuilder MapEndpoint<TRequest, TResponse, TInput>(
        this IEndpointRouteBuilder app, HttpMethod httpMethod, string pattern, Func<TInput, TRequest> mapIncomingRequest
    )
    {
        var endpoint = app.MapMethods( pattern, [httpMethod.ToString()],
            async (TInput input, INexusController<TRequest, TResponse> sender, CancellationToken cancellationToken) =>
            {
                var result = await sender.Handle(mapIncomingRequest(input), cancellationToken);

                return result.ToHttpResult();
            }
        );
        return endpoint;
    }
    
    public static RouteHandlerBuilder MapEndpoint<TRequest, TResponse>(
        this IEndpointRouteBuilder app, HttpMethod httpMethod, string pattern
    )  => app.MapEndpoint<TRequest, TResponse, TRequest>(httpMethod, pattern, e => e);
}