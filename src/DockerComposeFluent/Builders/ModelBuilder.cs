using System.Collections.Generic;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Builders
{
    /// <summary>
    /// Fluently builds a <see cref="ModelDefinition"/>: a language model the application uses.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/models.md"/>
    /// </summary>
    /// <remarks>Requires Compose 2.38.0 or later.</remarks>
    public sealed class ModelBuilder
    {
        private ModelDefinition _definition = new ModelDefinition();

        /// <summary>
        /// Sets a custom name for this model.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="name">The name.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithName(string name)
        {
            Guard.NotNullOrWhiteSpace(name, nameof(name));

            _definition = _definition with { Name = name };
            return this;
        }

        /// <summary>
        /// Sets the language model to run. This is required.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="model">The model, for example <c>ai/smollm2</c>.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithModel(string model)
        {
            Guard.NotNullOrWhiteSpace(model, nameof(model));

            _definition = _definition with { Model = model };
            return this;
        }

        /// <summary>
        /// Sets the context window size of the model.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="contextSize">The size in tokens.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithContextSize(int contextSize)
        {
            if (contextSize < 0)
            {
                throw new System.ArgumentOutOfRangeException(nameof(contextSize), contextSize, "The context size must not be negative.");
            }

            _definition = _definition with { ContextSize = contextSize };
            return this;
        }

        /// <summary>
        /// Adds a raw flag to pass to the inference engine. Each call adds another flag.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="runtimeFlag">The flag, for example <c>--verbose</c>.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithRuntimeFlags(string runtimeFlag)
        {
            Guard.NotNullOrWhiteSpace(runtimeFlag, nameof(runtimeFlag));

            _definition = _definition with { RuntimeFlags = Collections.Append(_definition.RuntimeFlags, runtimeFlag) };
            return this;
        }

        /// <summary>
        /// Adds several raw flags to pass to the inference engine.
        /// </summary>
        /// <remarks>Requires Compose 2.38.0 or later.</remarks>
        /// <param name="runtimeFlags">The flags.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithRuntimeFlags(IEnumerable<string> runtimeFlags)
        {
            Guard.NotNull(runtimeFlags, nameof(runtimeFlags));

            foreach (string runtimeFlag in runtimeFlags)
            {
                WithRuntimeFlags(runtimeFlag);
            }

            return this;
        }

        /// <summary>
        /// Sets an extension field on this model. Setting the same key again replaces its value. Compose
        /// ignores these; they exist for the file's own reuse (YAML anchors) or for tooling.
        /// <see href="https://github.com/compose-spec/compose-spec/blob/main/11-extension.md"/>
        /// </summary>
        /// <param name="key">The field key, which must start with <c>x-</c>.</param>
        /// <param name="value">The field value, serialised as-is.</param>
        /// <returns>This builder.</returns>
        public ModelBuilder WithExtension(string key, object? value)
        {
            _definition = _definition with { Extensions = ExtensionsMutator.Set(_definition.Extensions, key, value, nameof(key)) };
            return this;
        }

        /// <summary>
        /// Creates the model from the values set so far.
        /// </summary>
        /// <returns>An immutable <see cref="ModelDefinition"/>.</returns>
        public ModelDefinition Build()
        {
            Guard.NotNullOrWhiteSpace(_definition.Model, "model");
            return _definition;
        }
    }
}
