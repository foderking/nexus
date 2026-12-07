namespace Nexus.Core.Models;

public interface INexusController<in TRequest, TResponse>
{
    public Task<NexusResult<ApiResult<TResponse>, ApiError>> Handle(TRequest request, CancellationToken cancellationToken);
}