using DockerComposeFluent.Models;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace DockerComposeFluent.Serialisation
{
    /// <summary>
    /// Writes a <see cref="ModelDefinition"/> as a top-level <c>models</c> entry.
    /// </summary>
    internal sealed class ModelDefinitionYamlConverter : YamlConverter<ModelDefinition>
    {
        /// <inheritdoc />
        protected override void Write(IEmitter emitter, ModelDefinition value, ObjectSerializer serialiser)
        {
            emitter.StartMapping();
            emitter.WriteOptionalInteger("context_size", value.ContextSize);
            emitter.WriteOptionalScalar("model", value.Model);
            emitter.WriteOptionalScalar("name", value.Name);
            emitter.WriteOptionalStringSequence("runtime_flags", value.RuntimeFlags);
            emitter.WriteExtensions(value.Extensions, serialiser);
            emitter.EndMapping();
        }
    }
}
