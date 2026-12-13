namespace DockerComposeFluent.Models
{
    /// <summary>
    /// How a bind mount treats the mounts nested under its source, as specified by <c>bind.recursive</c>.
    /// <see href="https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#volumes"/>
    /// </summary>
    /// <remarks>Requires Compose 2.30.0 or later.</remarks>
    public enum BindRecursive
    {
        /// <summary>
        /// The nested mounts are bound too (<c>enabled</c>).
        /// </summary>
        Enabled,

        /// <summary>
        /// Only the source itself is bound (<c>disabled</c>).
        /// </summary>
        Disabled,

        /// <summary>
        /// The nested mounts are bound, and are read-only where they allow it (<c>writable</c>).
        /// </summary>
        Writable,

        /// <summary>
        /// The nested mounts are bound read-only (<c>readonly</c>).
        /// </summary>
        Readonly
    }
}
