using DockerComposeFluent.Builders;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Tests.Unit.Golden.Scenarios
{
    /// <summary>
    /// The top-level <c>models</c> and service <c>models</c> golden scenarios.
    /// </summary>
    internal static class ModelsScenarios
    {
        [Scenario]
        internal static DockerComposeFile Forms()
        {
            return new DockerComposeBuilder()
                .WithService("plain", service => service
                    .WithImage("example/app")
                    .WithModels(new[] { "small" }))
                .WithService("configured", service => service
                    .WithImage("example/app")
                    .WithModel("small")
                    .WithModel("large", model => model
                        .WithEndpointVariable("LLM_URL")
                        .WithModelVariable("LLM_MODEL")))
                .WithModel("small", "ai/smollm2")
                .WithModel("large", model => model
                    .WithName("big-model")
                    .WithModel("ai/llama3.3")
                    .WithContextSize(4096)
                    .WithRuntimeFlags("--verbose")
                    .WithRuntimeFlags(new[] { "--no-prefill-assistant" })
                    .WithExtension("x-note", "shared"))
                .Build();
        }

        [Scenario]
        internal static DockerComposeFile ListForm()
        {
            return new DockerComposeBuilder()
                .WithService("app", service => service
                    .WithImage("example/app")
                    .WithModels(new[] { "small", "large" }))
                .WithModel("small", "ai/smollm2")
                .WithModel("large", "ai/llama3.3")
                .Build();
        }
    }
}
