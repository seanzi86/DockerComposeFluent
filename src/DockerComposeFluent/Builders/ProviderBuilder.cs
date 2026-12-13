using System.Collections.Generic;
using System.Linq;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Builders
{
    /// <summary>
    /// Fluently builds a <see cref="ProviderDefinition"/>: the external component that manages a service.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/05-services.md#provider"/>
    /// </summary>
    /// <remarks>Requires Compose 2.36.0 or later.</remarks>
    public sealed class ProviderBuilder
    {
        private ProviderDefinition _definition = new ProviderDefinition();

        /// <summary>
        /// Sets the external component Compose uses to set up and tear down the service. This is required.
        /// </summary>
        /// <remarks>Requires Compose 2.36.0 or later.</remarks>
        /// <param name="type">The provider type, for example <c>awesomecloud</c>.</param>
        /// <returns>This builder.</returns>
        public ProviderBuilder WithType(string type)
        {
            Guard.NotNullOrWhiteSpace(type, nameof(type));

            _definition = _definition with { Type = type };
            return this;
        }

        /// <summary>
        /// Sets a provider option to one value. Setting the same key again replaces its values.
        /// </summary>
        /// <remarks>Requires Compose 2.36.0 or later.</remarks>
        /// <param name="key">The option name.</param>
        /// <param name="value">The option value, written as a string.</param>
        /// <returns>This builder.</returns>
        public ProviderBuilder WithOption(string key, string value)
        {
            Guard.NotNull(value, nameof(value));

            return WithOption(key, new[] { value });
        }

        /// <summary>
        /// Sets a provider option to several values. Setting the same key again replaces its values.
        /// </summary>
        /// <remarks>Requires Compose 2.36.0 or later.</remarks>
        /// <param name="key">The option name.</param>
        /// <param name="values">The option values, written as strings.</param>
        /// <returns>This builder.</returns>
        public ProviderBuilder WithOption(string key, IEnumerable<string> values)
        {
            Guard.NotNullOrWhiteSpace(key, nameof(key));
            Guard.NotNull(values, nameof(values));

            IReadOnlyList<string> list = Collections.Seal(values.ToList());
            _definition = _definition with { Options = Collections.With(_definition.Options, key, list) };
            return this;
        }

        /// <summary>
        /// Sets an extension field on this provider. Setting the same key again replaces its value. Compose
        /// ignores these; they exist for the file's own reuse (YAML anchors) or for tooling.
        /// <see href="https://github.com/compose-spec/compose-spec/blob/main/11-extension.md"/>
        /// </summary>
        /// <param name="key">The field key, which must start with <c>x-</c>.</param>
        /// <param name="value">The field value, serialised as-is.</param>
        /// <returns>This builder.</returns>
        public ProviderBuilder WithExtension(string key, object? value)
        {
            _definition = _definition with { Extensions = ExtensionsMutator.Set(_definition.Extensions, key, value, nameof(key)) };
            return this;
        }

        /// <summary>
        /// Creates the provider from the values set so far.
        /// </summary>
        /// <returns>An immutable <see cref="ProviderDefinition"/>.</returns>
        public ProviderDefinition Build()
        {
            Guard.NotNullOrWhiteSpace(_definition.Type, "type");
            return _definition;
        }
    }
}
