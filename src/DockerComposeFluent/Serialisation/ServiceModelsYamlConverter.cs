using System.Collections.Generic;
using System.Linq;
using DockerComposeFluent.Models;
using YamlDotNet.Core;
using YamlDotNet.Core.Events;
using YamlDotNet.Serialization;

namespace DockerComposeFluent.Serialisation
{
    /// <summary>
    /// Writes the models of a service as a list of names when no model has settings, or as a mapping
    /// of names to settings otherwise, since Compose does not allow the two forms to be mixed.
    /// </summary>
    internal sealed class ServiceModelsYamlConverter : YamlConverter<IReadOnlyDictionary<string, ModelReference>>
    {
        /// <inheritdoc />
        protected override void Write(IEmitter emitter, IReadOnlyDictionary<string, ModelReference> value, ObjectSerializer serialiser)
        {
            if (value.Values.All(reference => reference.IsEmpty))
            {
                emitter.StartSequence(SequenceStyle.Block);
                foreach (string name in value.Keys)
                {
                    emitter.WriteScalar(name);
                }

                emitter.EndSequence();
                return;
            }

            emitter.StartMapping();
            foreach (KeyValuePair<string, ModelReference> entry in value)
            {
                emitter.WriteScalar(entry.Key);

                if (entry.Value.IsEmpty)
                {
                    emitter.StartMapping();
                    emitter.EndMapping();
                }
                else
                {
                    serialiser(entry.Value, typeof(ModelReference));
                }
            }

            emitter.EndMapping();
        }
    }
}
