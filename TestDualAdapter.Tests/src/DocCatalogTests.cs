using TestDualAdapter.Core;

namespace TestDualAdapter.Tests;

public class DocCatalogTests
{
    [Fact]
    public void Get_returns_embedded_overview()
    {
        var overview = DocCatalog.Get("overview");
        Assert.NotNull(overview);
        Assert.Contains("Topics", overview);
    }

    [Fact]
    public void Get_is_case_insensitive()
    {
        Assert.Equal(DocCatalog.Get("overview"), DocCatalog.Get("OVERVIEW"));
    }

    [Fact]
    public void Get_unknown_topic_returns_null()
    {
        Assert.Null(DocCatalog.Get("no-such-topic"));
    }

    [Fact]
    public void ListTopics_contains_the_sample_topics()
    {
        var topics = DocCatalog.ListTopics();
        Assert.Contains("overview", topics);
        Assert.Contains("conventions", topics);
    }
}
