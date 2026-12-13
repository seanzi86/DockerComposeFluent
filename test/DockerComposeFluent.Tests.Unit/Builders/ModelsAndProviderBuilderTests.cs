using System;
using DockerComposeFluent.Builders;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Tests.Unit.Builders
{
    public class ModelsAndProviderBuilderTests
    {
        [Fact]
        public void ModelBuilder_SetsEverySetting()
        {
            ModelDefinition model = new ModelBuilder()
                .WithName("big")
                .WithModel("ai/llama3.3")
                .WithContextSize(4096)
                .WithRuntimeFlags("--verbose")
                .WithRuntimeFlags(new[] { "--a", "--b" })
                .WithExtension("x-note", 1)
                .Build();

            Assert.Equal("big", model.Name);
            Assert.Equal("ai/llama3.3", model.Model);
            Assert.Equal(4096, model.ContextSize);
            Assert.Equal(new[] { "--verbose", "--a", "--b" }, model.RuntimeFlags);
            Assert.Equal(1, model.Extensions["x-note"]);
        }

        [Fact]
        public void ModelBuilder_WithoutAModel_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ModelBuilder().WithName("x").Build());
            Assert.Throws<ArgumentException>(() => new ModelBuilder().WithModel(" "));
            Assert.Throws<ArgumentOutOfRangeException>(() => new ModelBuilder().WithContextSize(-1));
        }

        [Fact]
        public void ModelReferenceBuilder_IsEmptyUntilASettingIsUsed()
        {
            Assert.True(new ModelReferenceBuilder().Build().IsEmpty);
            Assert.False(new ModelReferenceBuilder().WithEndpointVariable("URL").Build().IsEmpty);
            Assert.False(new ModelReferenceBuilder().WithModelVariable("NAME").Build().IsEmpty);
            Assert.False(new ModelReferenceBuilder().WithExtension("x-a", true).Build().IsEmpty);
        }

        [Fact]
        public void ServiceBuilder_WithModel_ReplacesTheSameModel()
        {
            ServiceDefinition service = new ServiceBuilder()
                .WithModel("small")
                .WithModel("small", model => model.WithEndpointVariable("URL"))
                .WithModels(new[] { "large" })
                .Build();

            Assert.Equal(new[] { "small", "large" }, service.Models.Keys);
            Assert.Equal("URL", service.Models["small"].EndpointVariable);
            Assert.Throws<ArgumentException>(() => new ServiceBuilder().WithModel(" "));
        }

        [Fact]
        public void DockerComposeBuilder_WithModel_AddsTheModel()
        {
            DockerComposeFile file = new DockerComposeBuilder().WithModel("small", "ai/smollm2").Build();

            Assert.Equal("ai/smollm2", file.Models["small"].Model);
        }

        [Fact]
        public void ProviderBuilder_SetsTypeAndOptions()
        {
            ProviderDefinition provider = new ProviderBuilder()
                .WithType("awesomecloud")
                .WithOption("type", "mysql")
                .WithOption("zones", new[] { "a", "b" })
                .WithOption("type", "postgres")
                .Build();

            Assert.Equal("awesomecloud", provider.Type);
            Assert.Equal(new[] { "postgres" }, provider.Options["type"]);
            Assert.Equal(new[] { "a", "b" }, provider.Options["zones"]);
        }

        [Fact]
        public void ProviderBuilder_WithoutAType_Throws()
        {
            Assert.Throws<ArgumentException>(() => new ProviderBuilder().WithOption("a", "b").Build());
            Assert.Throws<ArgumentException>(() => new ProviderBuilder().WithOption(" ", "b"));
            Assert.Throws<ArgumentNullException>(() => new ProviderBuilder().WithOption("a", (string)null!));
        }

        [Fact]
        public void ServiceBuilder_WithProvider_SetsTheProvider()
        {
            Assert.Equal("awesomecloud", new ServiceBuilder().WithProvider("awesomecloud").Build().Provider!.Type);
            Assert.Null(new ServiceBuilder().Build().Provider);
        }
    }
}
