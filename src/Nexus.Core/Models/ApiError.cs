using Microsoft.AspNetCore.Http;

namespace Nexus.Core.Models;

public record ApiError(int StatusCode, string Message) : NexusError
{
    public static ApiError BadRequest(string Message) => 
        new(StatusCodes.Status400BadRequest, Message);
    public static ApiError Unauthorized(string Message) => 
        new(StatusCodes.Status401Unauthorized, Message);
    public static ApiError Forbidden(string Message) => 
        new(StatusCodes.Status403Forbidden, Message);
    public static ApiError NotFound(string Message) => 
        new(StatusCodes.Status404NotFound, Message);
    public static ApiError Conflict(string Message) => 
        new(StatusCodes.Status409Conflict, Message);
    public static ApiError Unprocessable(string Message) => 
        new(StatusCodes.Status422UnprocessableEntity, Message);
    public static ApiError TooManyRequests(string Message) => 
        new(StatusCodes.Status429TooManyRequests, Message);
    public static ApiError ServerError(string Message = "An unexpected error occurred on the server.") => 
        new(StatusCodes.Status500InternalServerError, Message);
};