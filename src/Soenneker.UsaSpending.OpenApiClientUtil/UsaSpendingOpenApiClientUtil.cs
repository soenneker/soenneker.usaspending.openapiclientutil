using Microsoft.Kiota.Abstractions.Authentication;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Kiota.Http.HttpClientLibrary;
using Soenneker.Extensions.ValueTask;
using Soenneker.UsaSpending.HttpClients.Abstract;
using Soenneker.UsaSpending.OpenApiClientUtil.Abstract;
using Soenneker.UsaSpending.OpenApiClient;
using Soenneker.Utils.AsyncSingleton;

namespace Soenneker.UsaSpending.OpenApiClientUtil;

public sealed class UsaSpendingOpenApiClientUtil : IUsaSpendingOpenApiClientUtil
{
    private readonly AsyncSingleton<UsaSpendingOpenApiClient> _client;

    public UsaSpendingOpenApiClientUtil(IUsaSpendingOpenApiHttpClient httpClientUtil)
    {
        _client = new AsyncSingleton<UsaSpendingOpenApiClient>(async token =>
        {
            HttpClient httpClient = await httpClientUtil.Get(token).NoSync();

            var requestAdapter = new HttpClientRequestAdapter(new AnonymousAuthenticationProvider(), httpClient: httpClient)
            {
                BaseUrl = httpClient.BaseAddress!.AbsoluteUri.TrimEnd('/')
            };

            return new UsaSpendingOpenApiClient(requestAdapter);
        });
    }

    public ValueTask<UsaSpendingOpenApiClient> Get(CancellationToken cancellationToken = default)
    {
        return _client.Get(cancellationToken);
    }

    public void Dispose()
    {
        _client.Dispose();
    }

    public ValueTask DisposeAsync()
    {
        return _client.DisposeAsync();
    }
}

