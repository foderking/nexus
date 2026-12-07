namespace Nexus.Core.Models;

public interface INexusController<in TRequest, TResponse>
{
    public Task<NexusResult<TResponse, ApiError>> Handle(TRequest request, CancellationToken cancellationToken);
}