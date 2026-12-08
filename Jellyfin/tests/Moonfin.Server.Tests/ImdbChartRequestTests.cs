using System.Linq;
using Moonfin.Server.Services;
using Xunit;

namespace Moonfin.Server.Tests;

/// <summary>
/// IMDb's GraphQL endpoint answers 403 unless the request looks like it came from imdb.com,
/// which since late November 2026 means the x-imdb-client-name header on top of Origin and Referer.
/// </summary>
public sealed class ImdbChartRequestTests
{
    [Fact]
    public void TheChartRequestCarriesTheImdbClientName()
    {
        using var request = ImdbListsTask.BuildChartRequest("https://caching.graphql.imdb.com/", "{ chartTitles { edges { node { id } } } }");

        Assert.True(request.Headers.TryGetValues(ImdbListsTask.ImdbClientNameHeader, out var values));
        Assert.Equal(ImdbListsTask.ImdbClientName, values!.Single());
    }

    [Fact]
    public void TheChartRequestStillLooksLikeTheImdbSite()
    {
        using var request = ImdbListsTask.BuildChartRequest("https://caching.graphql.imdb.com/", "{ chartTitles { edges { node { id } } } }");

        Assert.Equal("https://www.imdb.com", request.Headers.GetValues("Origin").Single());
        Assert.Equal("https://www.imdb.com/", request.Headers.Referrer?.ToString());
        Assert.Contains("Mozilla/5.0", request.Headers.UserAgent.ToString());
        Assert.Equal("application/json", request.Content?.Headers.ContentType?.MediaType);
    }
}
