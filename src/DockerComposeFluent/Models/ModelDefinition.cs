using System.Collections.Generic;

namespace DockerComposeFluent.Models
{
    /// <summary>
    /// A language model the application uses (the <c>models.&lt;name&gt;</c> entry), which services request
    /// through <c>services.&lt;name&gt;.models</c>. <see cref="Model"/> is required.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/models.md"/>
    /// </summary>
    /// <remarks>Requires Compose 2.38.0 or later.</remarks>
    public sealed record ModelDefinition
    {
        /// <summary>
        /// A custom name for this model, as specified by <c>name</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        public string? Name { get; init; }

        /// <summary>
        /// The language model to run, for example <c>ai/smollm2</c>, as specified by <c>model</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        public string? Model { get; init; }

        /// <summary>
        /// The context window size of the model, as specified by <c>context_size</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        public int? ContextSize { get; init; }

        /// <summary>
        /// Raw flags passed to the inference engine, as specified by <c>runtime_flags</c>. Empty when none are
        /// set.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        public IReadOnlyList<string> RuntimeFlags
        {
            get { return _runtimeFlags; }
            init { _runtimeFlags = Collections.Seal(value); }
        }

        private IReadOnlyList<string> _runtimeFlags = Collections.EmptyList<string>();

        /// <summary>
        /// The extension fields defined on this model, keyed by their <c>x-</c> name. Compose ignores
        /// these; they exist for the file's own reuse (YAML anchors) or for tooling.
        /// <see href="https://github.com/compose-spec/compose-spec/blob/main/11-extension.md"/>
        /// </summary>
        public IReadOnlyDictionary<string, object?> Extensions
        {
            get { return _extensions; }
            init { _extensions = Collections.Seal(value); }
        }

        private IReadOnlyDictionary<string, object?> _extensions = Collections.EmptyDictionary<object?>();
    }
}
