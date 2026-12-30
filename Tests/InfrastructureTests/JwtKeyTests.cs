using FluentAssertions;
using Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Tests.InfrastructureTests;

public class JwtKeyTests
{
    [Theory]
    [InlineData(null, "*missing*")]
    [InlineData("", "*missing*")]
    [InlineData("too-short", "*too short*")]
    public void Startup_WithoutUsableKey_ShouldThrow(string? jwtKey, string expectedMessage)
    {
        var register = () => RegisterServices(jwtKey);

        register.Should().Throw<InvalidOperationException>().WithMessage(expectedMessage);
    }

    [Fact]
    public void Startup_WithUsableKey_ShouldNotThrow()
    {
        var register = () => RegisterServices("a-test-key-that-is-long-enough-123");

        register.Should().NotThrow();
    }

    private static void RegisterServices(string? jwtKey)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = jwtKey,
                ["Jwt:Issuer"] = "test",
                ["Jwt:Audience"] = "test"
            })
            .Build();

        new ServiceCollection().AddInfrastructureServices(configuration);
    }
}
