using System.Collections.Generic;

namespace DockerComposeFluent.Models
{
    /// <summary>
    /// The external component that manages a service's lifecycle instead of Compose (the
    /// <c>services.&lt;name&gt;.provider</c> entry). <see cref="Type"/> is required.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/05-services.md#provider"/>
    /// </summary>
    /// <remarks>Requires Compose 2.36.0 or later.</remarks>
    public sealed record ProviderDefinition
    {
        /// <summary>
        /// The external component Compose uses to set up and tear down the service, as specified by <c>type</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.36.0 or later.</remarks>
        public string? Type { get; init; }

        /// <summary>
        /// Provider-specific options, each with one or more values, as specified by <c>options</c>. A single value
        /// is written as a scalar and several as a list. Empty when none are set.
        /// </summary>
        /// <remarks>Requires Compose 2.36.0 or later.</remarks>
        public IReadOnlyDictionary<string, IReadOnlyList<string>> Options
        {
            get { return _options; }
            init { _options = Collections.Seal(value); }
        }

        private IReadOnlyDictionary<string, IReadOnlyList<string>> _options = Collections.EmptyDictionary<IReadOnlyList<string>>();

        /// <summary>
        /// The extension fields defined on this provider, keyed by their <c>x-</c> name. Compose ignores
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
