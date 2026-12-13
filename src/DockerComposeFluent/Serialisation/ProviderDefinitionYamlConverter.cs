using System.Collections.Generic;
using DockerComposeFluent.Models;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace DockerComposeFluent.Serialisation
{
    /// <summary>
    /// Writes a <see cref="ProviderDefinition"/> as the <c>provider</c> mapping of a service.
    /// </summary>
    internal sealed class ProviderDefinitionYamlConverter : YamlConverter<ProviderDefinition>
    {
        /// <inheritdoc />
        protected override void Write(IEmitter emitter, ProviderDefinition value, ObjectSerializer serialiser)
        {
            emitter.StartMapping();

            if (value.Options.Count > 0)
            {
                emitter.WriteKey("options");
                emitter.StartMapping();
                foreach (KeyValuePair<string, IReadOnlyList<string>> option in value.Options)
                {
                    if (option.Value.Count == 1)
                    {
                        emitter.WriteOptionalScalar(option.Key, option.Value[0]);
                    }
                    else
                    {
                        emitter.WriteOptionalStringSequence(option.Key, option.Value);
                    }
                }

                emitter.EndMapping();
            }

            emitter.WriteOptionalScalar("type", value.Type);
            emitter.WriteExtensions(value.Extensions, serialiser);
            emitter.EndMapping();
        }
    }
}
