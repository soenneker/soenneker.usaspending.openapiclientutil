using Soenneker.UsaSpending.OpenApiClient;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Soenneker.UsaSpending.OpenApiClientUtil.Abstract;

/// <summary>
/// Exposes a cached OpenAPI client instance.
/// </summary>
public interface IUsaSpendingOpenApiClientUtil : IDisposable, IAsyncDisposable
{
    /// <summary>Returns the typed client.</summary>
    ValueTask<UsaSpendingOpenApiClient> Get(CancellationToken cancellationToken = default);
}

