using System;
using DockerComposeFluent.Models;

namespace DockerComposeFluent.Serialisation
{
    /// <summary>
    /// The compose-spec spelling of each enum value.
    /// </summary>
    internal static class EnumNames
    {
        /// <summary>
        /// Gets the spelling of a port protocol, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(PortProtocol? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case PortProtocol.Tcp:
                    return "tcp";
                case PortProtocol.Udp:
                    return "udp";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a port mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(PortMode? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case PortMode.Host:
                    return "host";
                case PortMode.Ingress:
                    return "ingress";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a mount type.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling.</returns>
        internal static string Of(MountType value)
        {
            switch (value)
            {
                case MountType.Volume:
                    return "volume";
                case MountType.Bind:
                    return "bind";
                case MountType.Tmpfs:
                    return "tmpfs";
                case MountType.Image:
                    return "image";
                case MountType.Npipe:
                    return "npipe";
                case MountType.Cluster:
                    return "cluster";
                default:
                    throw Unknown(value);
            }
        }

        /// <summary>
        /// Gets the spelling of a bind propagation mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(BindPropagation? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case BindPropagation.Private:
                    return "private";
                case BindPropagation.RPrivate:
                    return "rprivate";
                case BindPropagation.Shared:
                    return "shared";
                case BindPropagation.RShared:
                    return "rshared";
                case BindPropagation.Slave:
                    return "slave";
                case BindPropagation.RSlave:
                    return "rslave";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a bind mount's recursive mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(BindRecursive? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case BindRecursive.Enabled:
                    return "enabled";
                case BindRecursive.Disabled:
                    return "disabled";
                case BindRecursive.Writable:
                    return "writable";
                case BindRecursive.Readonly:
                    return "readonly";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a SELinux label, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(SelinuxLabel? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case SelinuxLabel.Shared:
                    return "z";
                case SelinuxLabel.Private:
                    return "Z";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a restart policy.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling.</returns>
        internal static string Of(RestartPolicy value)
        {
            switch (value)
            {
                case RestartPolicy.No:
                    return "no";
                case RestartPolicy.Always:
                    return "always";
                case RestartPolicy.OnFailure:
                    return "on-failure";
                case RestartPolicy.UnlessStopped:
                    return "unless-stopped";
                default:
                    throw Unknown(value);
            }
        }

        /// <summary>
        /// Gets the spelling of a dependency condition.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling.</returns>
        internal static string Of(DependencyCondition value)
        {
            switch (value)
            {
                case DependencyCondition.ServiceStarted:
                    return "service_started";
                case DependencyCondition.ServiceHealthy:
                    return "service_healthy";
                case DependencyCondition.ServiceCompletedSuccessfully:
                    return "service_completed_successfully";
                default:
                    throw Unknown(value);
            }
        }

        /// <summary>
        /// Gets the spelling of an env-file format, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(EnvFileFormat? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case EnvFileFormat.Raw:
                    return "raw";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a deployment mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(DeployMode? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case DeployMode.Replicated:
                    return "replicated";
                case DeployMode.Global:
                    return "global";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of an endpoint mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(EndpointMode? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case EndpointMode.Vip:
                    return "vip";
                case EndpointMode.Dnsrr:
                    return "dnsrr";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a deploy restart condition, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(DeployRestartCondition? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case DeployRestartCondition.None:
                    return "none";
                case DeployRestartCondition.OnFailure:
                    return "on-failure";
                case DeployRestartCondition.Any:
                    return "any";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a rollback failure action, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(RollbackFailureAction? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case RollbackFailureAction.Continue:
                    return "continue";
                case RollbackFailureAction.Pause:
                    return "pause";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of an update failure action, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(UpdateFailureAction? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case UpdateFailureAction.Continue:
                    return "continue";
                case UpdateFailureAction.Pause:
                    return "pause";
                case UpdateFailureAction.Rollback:
                    return "rollback";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a rollout order, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(RolloutOrder? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case RolloutOrder.StopFirst:
                    return "stop-first";
                case RolloutOrder.StartFirst:
                    return "start-first";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a cgroup mode, or <c>null</c> when it is not set.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling, or <c>null</c>.</returns>
        internal static string? Of(CgroupMode? value)
        {
            if (value == null)
            {
                return null;
            }

            switch (value.Value)
            {
                case CgroupMode.Host:
                    return "host";
                case CgroupMode.Private:
                    return "private";
                default:
                    throw Unknown(value.Value);
            }
        }

        /// <summary>
        /// Gets the spelling of a watch action.
        /// </summary>
        /// <param name="value">The value.</param>
        /// <returns>The compose-spec spelling.</returns>
        internal static string Of(WatchAction value)
        {
            switch (value)
            {
                case WatchAction.Rebuild:
                    return "rebuild";
                case WatchAction.Sync:
                    return "sync";
                case WatchAction.Restart:
                    return "restart";
                case WatchAction.SyncAndRestart:
                    return "sync+restart";
                case WatchAction.SyncAndExec:
                    return "sync+exec";
                default:
                    throw Unknown(value);
            }
        }

        private static ArgumentOutOfRangeException Unknown<T>(T value)
            where T : struct
        {
            return new ArgumentOutOfRangeException(nameof(value), value, "Unknown " + typeof(T).Name + " value.");
        }
    }
}
