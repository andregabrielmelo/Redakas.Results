using System.Text.Json;

namespace Redakas.Results.Tests;

/// <summary>
/// A cache that stores JSON (HybridCache) keeps a result as System.Text.Json writes it, so both
/// cases must come back unchanged through the <c>[JsonUnion]</c> structural classifier.
/// </summary>
public class ResultJsonRoundTrip
{
    private sealed record Shopper(int Id, string Name);

    private static T RoundTrip<T>(T value) =>
        JsonSerializer.Deserialize<T>(JsonSerializer.Serialize(value))!;

    [Fact]
    public void KeepsAValue()
    {
        Result<Shopper> result = new Shopper(1, "Ada");

        var read = RoundTrip(result);

        read.ShouldSucceed().ShouldBe(new Shopper(1, "Ada"));
    }

    [Fact]
    public void KeepsAnError()
    {
        Result<Shopper> result = Result.NotFound("No such shopper.");

        var read = RoundTrip(result);

        read.ShouldFailWith(Result.NotFound("No such shopper."));
    }

    [Fact]
    public void KeepsAListOfValues()
    {
        Result<List<Shopper>> result = new List<Shopper> { new(1, "Ada"), new(2, "Grace") };

        var read = RoundTrip(result);

        read.ShouldSucceed().Count.ShouldBe(2);
    }
}
