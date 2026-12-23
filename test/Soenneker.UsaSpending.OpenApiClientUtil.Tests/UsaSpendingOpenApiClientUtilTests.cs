using Soenneker.UsaSpending.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.UsaSpending.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class UsaSpendingOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IUsaSpendingOpenApiClientUtil _openapiclientutil;

    public UsaSpendingOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IUsaSpendingOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesConfiguredClient()
    {
        var first = await _openapiclientutil.Get();
        var second = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(first, second)).IsTrue();
        var request = first.Api.V2.References.States.EmptyPathSegment.ToGetRequestInformation();
        await Assert.That(request.URI.AbsoluteUri).IsEqualTo("https://api.usaspending.gov/api/v2/references/states/");
    }
}


