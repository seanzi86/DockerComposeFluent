using DockerComposeFluent.Models;

namespace DockerComposeFluent.Builders
{
    /// <summary>
    /// Fluently builds a <see cref="ModelReference"/>: the settings for one model that a service uses.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#models"/>
    /// </summary>
    /// <remarks>Requires Compose 2.38.0 or later.</remarks>
    public sealed class ModelReferenceBuilder
    {
        private ModelReference _reference = new ModelReference();

        /// <summary>
        /// Sets the environment variable that receives the model's endpoint.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="endpointVariable">The variable name, for example <c>LLM_URL</c>.</param>
        /// <returns>This builder.</returns>
        public ModelReferenceBuilder WithEndpointVariable(string endpointVariable)
        {
            Guard.NotNullOrWhiteSpace(endpointVariable, nameof(endpointVariable));

            _reference = _reference with { EndpointVariable = endpointVariable };
            return this;
        }

        /// <summary>
        /// Sets the environment variable that receives the model's name.
        /// </summary>
        /// <remarks>Requires Compose 2.38.1 or later.</remarks>
        /// <param name="modelVariable">The variable name, for example <c>LLM_MODEL</c>.</param>
        /// <returns>This builder.</returns>
        public ModelReferenceBuilder WithModelVariable(string modelVariable)
        {
            Guard.NotNullOrWhiteSpace(modelVariable, nameof(modelVariable));

            _reference = _reference with { ModelVariable = modelVariable };
            return this;
        }

        /// <summary>
        /// Sets an extension field on this reference. Setting the same key again replaces its value. Compose
        /// ignores these; they exist for the file's own reuse (YAML anchors) or for tooling.
        /// <see href="https://github.com/compose-spec/compose-spec/blob/main/11-extension.md"/>
        /// </summary>
        /// <param name="key">The field key, which must start with <c>x-</c>.</param>
        /// <param name="value">The field value, serialised as-is.</param>
        /// <returns>This builder.</returns>
        public ModelReferenceBuilder WithExtension(string key, object? value)
        {
            _reference = _reference with { Extensions = ExtensionsMutator.Set(_reference.Extensions, key, value, nameof(key)) };
            return this;
        }

        /// <summary>
        /// Creates the reference from the values set so far.
        /// </summary>
        /// <returns>An immutable <see cref="ModelReference"/>.</returns>
        public ModelReference Build()
        {
            return _reference;
        }
    }
}
