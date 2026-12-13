using DockerComposeFluent.Builders;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Tests.Unit.Golden.Scenarios
{
    /// <summary>
    /// The service <c>provider</c> golden scenarios.
    /// </summary>
    internal static class ProviderScenarios
    {
        [Scenario]
        internal static DockerComposeFile Forms()
        {
            return new DockerComposeBuilder()
                .WithService("database", service => service
                    .WithProvider(provider => provider
                        .WithType("awesomecloud")
                        .WithOption("type", "mysql")
                        .WithOption("foo", "bar")
                        .WithOption("zones", new[] { "a", "b" })
                        .WithExtension("x-owner", "data-team")))
                .WithService("cache", service => service.WithProvider("awesomecloud"))
                .WithService("app", service => service
                    .WithImage("example/app")
                    .WithDependsOn("database"))
                .Build();
        }
    }
}
