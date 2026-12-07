using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Routing;
using Nexus.Core.Models;

namespace Nexus.Application.Endpoints;

public static class EndpointExtension
{
    public static Results<
        //Ok,
        Ok<TResponse>,
        //UnprocessableEntity<ApiResponse<T>>,
        //InternalServerError<ApiResponse<T>>,
        ProblemHttpResult
        //InternalServerError,
        //UnauthorizedHttpResult,
        //ForbidHttpResult
        //JsonHttpResult<ApiResponse<T>>
    > ToHttpResult<TResponse>(this NexusResult<TResponse, ApiError> result) =>
        result switch
        {
            NexusResult<TResponse,ApiError>.Success(var response) => 
                TypedResults.Ok(response),
            NexusResult<TResponse,ApiError>.Failure(var (statusCode, message)) => 
                TypedResults.Problem(
                    statusCode: statusCode,
                    title: message
                ),
            _ => 
                throw new InvalidOperationException()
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