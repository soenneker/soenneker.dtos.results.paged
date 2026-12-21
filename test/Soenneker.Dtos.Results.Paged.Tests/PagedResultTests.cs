using Soenneker.Tests.Unit;

namespace Soenneker.Dtos.Results.Paged.Tests;

public sealed class PagedResultTests : UnitTest
{
    [Test]
    public void DefaultListsAreIndependent()
    {
        var first = new PagedResult<int>();
        var second = new PagedResult<int>();
        if (!ReferenceEquals(first.Items, first.Items) || ReferenceEquals(first.Items, second.Items))
            throw new System.InvalidOperationException("Each instance must retain its own default list.");

        second.Items = first.Items;
        if (!ReferenceEquals(first.Items, second.Items))
            throw new System.InvalidOperationException("Replacing the list must preserve the supplied instance.");
    }

    [Test]
    public void ExplicitNullIsPreserved()
    {
        var value = System.Text.Json.JsonSerializer.Deserialize<PagedResult<int>>("""{"items":null}""")!;
        if (value.Items is not null)
            throw new System.InvalidOperationException("An explicit null should not create a list.");
    }
}
