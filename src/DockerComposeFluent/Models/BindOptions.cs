using System.Collections.Generic;

namespace DockerComposeFluent.Models
{
    /// <summary>
    /// Extra options for a bind mount, as specified by <c>bind</c>.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#volumes"/>
    /// </summary>
    public sealed record BindOptions
    {
        /// <summary>
        /// Whether to create a directory at the source path on the host if it does not exist,
        /// as specified by <c>create_host_path</c>.
        /// </summary>
        public bool? CreateHostPath { get; init; }

        /// <summary>
        /// The propagation mode used for the bind, as specified by <c>propagation</c>.
        /// </summary>
        public BindPropagation? Propagation { get; init; }

        /// <summary>
        /// How the mounts nested under the source are bound, as specified by <c>recursive</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.30.0 or later.</remarks>
        public BindRecursive? Recursive { get; init; }

        /// <summary>
        /// The SELinux re-labelling option, as specified by <c>selinux</c>.
        /// </summary>
        /// <remarks>Requires Compose 2.3.0 or later.</remarks>
        public SelinuxLabel? Selinux { get; init; }

        /// <summary>
        /// The extension fields defined on these bind options, keyed by their <c>x-</c> name. Compose ignores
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
