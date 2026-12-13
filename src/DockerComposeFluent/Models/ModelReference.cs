using System.Collections.Generic;

namespace DockerComposeFluent.Models
{
    /// <summary>
    /// The settings for one model that a service uses (an entry of <c>services.&lt;name&gt;.models</c>). A
    /// service whose models all have no settings is written as a plain list of model names.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#models"/>
    /// </summary>
    /// <remarks>Requires Compose 2.38.0 or later.</remarks>
    public sealed record ModelReference
    {
        /// <summary>
        /// The environment variable set to the model's endpoint, as specified by <c>endpoint_var</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        public string? EndpointVariable { get; init; }

        /// <summary>
        /// The environment variable set to the model's name, as specified by <c>model_var</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.38.1 or later.</remarks>
        public string? ModelVariable { get; init; }

        /// <summary>
        /// The extension fields defined on this reference, keyed by their <c>x-</c> name. Compose ignores
        /// these; they exist for the file's own reuse (YAML anchors) or for tooling.
        /// <see href="https://github.com/compose-spec/compose-spec/blob/main/11-extension.md"/>
        /// </summary>
        public IReadOnlyDictionary<string, object?> Extensions
        {
            get { return _extensions; }
            init { _extensions = Collections.Seal(value); }
        }

        private IReadOnlyDictionary<string, object?> _extensions = Collections.EmptyDictionary<object?>();

        /// <summary>
        /// Whether no setting is used, so the reference is just a model name.
        /// </summary>
        public bool IsEmpty
        {
            get { return EndpointVariable == null && ModelVariable == null && Extensions.Count == 0; }
        }
    }
}
