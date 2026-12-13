using DockerComposeFluent.Models;
using YamlDotNet.Core;
using YamlDotNet.Serialization;

namespace DockerComposeFluent.Serialisation
{
    /// <summary>
    /// Writes a <see cref="ModelReference"/> as the settings for one model of a service.
    /// </summary>
    internal sealed class ModelReferenceYamlConverter : YamlConverter<ModelReference>
    {
        /// <inheritdoc />
        protected override void Write(IEmitter emitter, ModelReference value, ObjectSerializer serialiser)
        {
            emitter.StartMapping();
            emitter.WriteOptionalScalar("endpoint_var", value.EndpointVariable);
            emitter.WriteOptionalScalar("model_var", value.ModelVariable);
            emitter.WriteExtensions(value.Extensions, serialiser);
            emitter.EndMapping();
        }
    }
}
