---
sidebar_position: 4
---

# Supported properties

Every property below has a `WithX` builder method that produces it; see the [API reference](./api-reference)
for the exact overloads. "Since Compose" is the minimum Docker Compose version the property needs, taken from
the library's own `<remarks>` on that property; "Core spec" means there's no extra requirement.

**Not supported yet:** top-level `jobs`. It is the newest part of the specification, which Compose only began
supporting in 5.6.0 and completed in 5.8.0, so it is planned for after 1.0. A `pre_start` step supports the seven
attributes the specification documents (`command`, `image`, `user`, `privileged`, `working_dir`, `environment` and
`per_replica`), not the full container specification Compose accepts.

<!-- supported-properties:begin -->

### Include (`include`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `path` | The paths to the Compose files to include. | 2.19.1+ |
| `env_file` | The paths to environment files that provide default values when interpolating variables in the included files. | 2.19.1+ |
| `project_directory` | The directory relative paths in the included file are resolved against. | Core spec |

### Services (`services.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`image`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#image) | The image to start the container from. | Core spec |
| [`command`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#command) | The command that overrides the image's default command. | Core spec |
| [`container_name`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#container_name) | The custom container name. | Core spec |
| [`depends_on`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#depends_on) | The services this service depends on and their settings, keyed by service name. | Core spec |
| [`deploy`](https://github.com/compose-spec/compose-spec/blob/main/deploy.md) | Deployment metadata for the service, so a platform such as Docker Swarm can allocate and configure resources for it. | Core spec |
| [`entrypoint`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#entrypoint) | The entrypoint that overrides the image's default entrypoint. | Core spec |
| [`env_file`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#env_file) | The files to read environment variables from. | Core spec |
| [`environment`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#environment) | The environment variables set in the container. | Core spec |
| [`extends`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#extends) | The other service this service extends, sharing its configuration as a base. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#labels) | The labels attached to the service. | Core spec |
| [`label_file`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#label_file) | The files to load labels from. | 2.32.0+ |
| [`healthcheck`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | The check that decides whether the service's containers are healthy. | Core spec |
| [`models`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#models) | The language models the service uses and their settings, keyed by model name. | 2.38.0+ |
| [`provider`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#provider) | The external component that manages this service instead of Compose. | 2.36.0+ |
| [`networks`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#networks) | The networks the service joins and their settings, keyed by network name. | Core spec |
| [`platform`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#platform) | The target platform to run the container on. | Core spec |
| [`ports`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#ports) | The ports to expose. | Core spec |
| [`restart`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#restart) | When the container is restarted. | Core spec |
| [`logging`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#logging) | The logging configuration. | Core spec |
| [`profiles`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#profiles) | The profiles the service is enabled under. | Core spec |
| [`configs`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#configs) | The configs this service is granted access to. | Core spec |
| [`secrets`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#secrets) | The secrets this service is granted access to. | Core spec |
| [`volumes`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#volumes) | The mounts (volumes, bind mounts and so on). | Core spec |
| [`attach`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#attach) | Whether Compose collects the service's logs when attached (`docker compose up`). | 2.20.0+ |
| [`domainname`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#domainname) | The custom domain name for the container. | Core spec |
| [`hostname`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#hostname) | The custom hostname for the container. | Core spec |
| [`init`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#init) | Whether to run an init process inside the container that forwards signals and reaps processes. | Core spec |
| [`isolation`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#isolation) | The container isolation technology; supported values are platform-specific. | Core spec |
| [`mac_address`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#mac_address) | The MAC address of the container. | Core spec |
| [`privileged`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#privileged) | Whether the container has extended privileges. | Core spec |
| [`pull_policy`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#pull_policy) | When to pull the image: `always`, `never`, `missing`, `if_not_present`, `build`, `refresh`, `daily`, `weekly` or `every_<duration>`. | Core spec |
| [`pull_refresh_after`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#pull_policy) | How long after which to refresh the image, as a compose-spec duration, used with a `refresh` pull policy. | 2.34.0+ |
| [`read_only`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#read_only) | Whether the container's filesystem is mounted read-only. | Core spec |
| [`runtime`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#runtime) | The runtime to use for the container, for example `runc`. | Core spec |
| [`scale`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#scale) | The number of containers to run for the service. | Core spec |
| [`stdin_open`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#stdin_open) | Whether to keep STDIN open even if not attached. | Core spec |
| [`stop_grace_period`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#stop_grace_period) | How long to wait for the container to stop gracefully before sending SIGKILL, as a compose-spec duration. | Core spec |
| [`stop_signal`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#stop_signal) | The signal used to stop the container, for example `SIGTERM`. | Core spec |
| [`tty`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#tty) | Whether to allocate a pseudo-TTY. | Core spec |
| [`use_api_socket`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#use_api_socket) | Whether to bind mount the Docker API socket and its required auth into the container. | 2.37.2+ |
| [`user`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#user) | The username or UID to run the container process as. | Core spec |
| [`working_dir`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#working_dir) | The working directory the entrypoint or command runs in. | Core spec |
| [`network_mode`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#network_mode) | The network mode of the container, for example `host`, `none` or `service:<name>`. | Core spec |
| [`ipc`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#ipc) | The IPC isolation mode, for example `shareable` or `service:<name>`. | Core spec |
| [`pid`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#pid) | The PID namespace mode, for example `host` or `service:<name>`. | Core spec |
| [`umask`](https://github.com/compose-spec/compose-spec/blob/main/schema/compose-spec.json) | The file mode creation mask of the container's processes. | 5.7.0+ |
| [`uts`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#uts) | The UTS namespace mode, for example `host`. | 2.15.1+ |
| [`userns_mode`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#userns_mode) | The user namespace mode, for example `host`. | Core spec |
| [`cgroup`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cgroup) | The cgroup namespace to join. | 2.16.0+ |
| [`cgroup_parent`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cgroup_parent) | The parent cgroup for the container. | Core spec |
| [`cap_add`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cap_add) | The Linux capabilities to add, for example `NET_ADMIN`. | Core spec |
| [`cap_drop`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cap_drop) | The Linux capabilities to drop, for example `ALL`. | Core spec |
| [`security_opt`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#security_opt) | The security options for the container, for example `no-new-privileges:true`. | Core spec |
| [`group_add`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#group_add) | The additional groups (names or numeric IDs) the container user joins. | Core spec |
| [`device_cgroup_rules`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#device_cgroup_rules) | The device cgroup rules, for example `c 1:3 mr`. | Core spec |
| [`dns`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#dns) | The custom DNS servers. | Core spec |
| [`dns_opt`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#dns_opt) | The custom DNS options. | Core spec |
| [`dns_search`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#dns_search) | The custom DNS search domains. | Core spec |
| [`expose`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#expose) | The ports exposed to linked services without publishing them to the host, for example `3000` or `8000-8010`. | Core spec |
| [`links`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#links) | The links to other services, as `service` or `service:alias`. | Core spec |
| [`external_links`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#external_links) | The links to containers started outside this file, as `container` or `container:alias`. | Core spec |
| [`volumes_from`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#volumes_from) | The services or containers to mount all volumes from, as `service`, `service:ro` or `container:name`. | Core spec |
| [`tmpfs`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#tmpfs) | The temporary filesystems to mount, as paths with optional options. | Core spec |
| [`cpus`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpus) | The number of CPUs the container can use, for example `0.5`. | Core spec |
| [`cpu_count`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_count) | The number of usable CPUs (Windows). | Core spec |
| [`cpu_percent`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_percent) | The percentage of usable CPU (Windows), from 0 to 100. | Core spec |
| [`cpu_shares`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_shares) | The relative CPU weight. | Core spec |
| [`cpu_quota`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_quota) | The CFS CPU quota in microseconds. | Core spec |
| [`cpu_period`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_period) | The CFS CPU period in microseconds. | Core spec |
| [`cpu_rt_period`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_rt_period) | The CPU real-time period in microseconds. | Core spec |
| [`cpu_rt_runtime`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpu_rt_runtime) | The CPU real-time runtime in microseconds. | Core spec |
| [`cpuset`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#cpuset) | The CPUs the container may run on, for example `0-3` or `0,1`. | Core spec |
| [`mem_limit`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#mem_limit) | The memory limit, as a compose-spec byte value such as `512m`. | Core spec |
| [`mem_reservation`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#mem_reservation) | The soft memory limit, as a compose-spec byte value such as `256m`. | Core spec |
| [`memswap_limit`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#memswap_limit) | The memory plus swap limit, as a compose-spec byte value; `-1` is unlimited swap. | Core spec |
| [`mem_swappiness`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#mem_swappiness) | How readily the kernel swaps container memory, from 0 to 100. | Core spec |
| [`oom_kill_disable`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#oom_kill_disable) | Whether to disable the out-of-memory killer for the container. | Core spec |
| [`oom_score_adj`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#oom_score_adj) | The out-of-memory preference, from -1000 to 1000. | Core spec |
| [`pids_limit`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#pids_limit) | The maximum number of processes, or `-1` for unlimited. | Core spec |
| [`shm_size`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#shm_size) | The size of `/dev/shm`, as a compose-spec byte value such as `64m`. | Core spec |
| [`blkio_config`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#blkio_config) | The block I/O configuration. | Core spec |
| [`credential_spec`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#credential_spec) | The credential spec for a managed service account. | Core spec |
| [`devices`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#devices) | The host devices made available in the container. | Core spec |
| [`extra_hosts`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#extra_hosts) | The additional hostnames added to the container's `/etc/hosts`, keyed by hostname with the address as the value. | Core spec |
| [`gpus`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#gpus) | The GPUs the container may use. | 2.30.0+ |
| [`storage_opt`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#storage_opt) | The storage driver options for the container. | Core spec |
| [`sysctls`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#sysctls) | The kernel parameters to set in the container. | Core spec |
| [`ulimits`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#ulimits) | The resource limits for processes in the container, keyed by limit name such as `nofile`. | Core spec |
| [`annotations`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#annotations) | The annotations attached to the container. | 2.18.0+ |
| [`post_start`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#post_start) | The commands run after the container starts. | 2.30.0+ |
| [`pre_stop`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#pre_stop) | The commands run before the container stops. | 2.30.0+ |
| [`build`](https://github.com/compose-spec/compose-spec/blob/main/build.md) | How to build the service's image from source. | Core spec |
| [`develop`](https://github.com/compose-spec/compose-spec/blob/main/develop.md) | The settings that help while developing the service, such as rules that react to file changes. | 2.22.0+ |
| [`pre_start`](https://github.com/compose-spec/compose-spec/blob/main/05-services.md#pre_start) | The init-container steps run to completion before the service starts, in order. | 5.3.0+ |

### Deploy (`services.<name>.deploy`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `mode` | The replication model. | Core spec |
| `endpoint_mode` | The service discovery method for external clients. | Core spec |
| `replicas` | The number of containers to run, when `Mode` is `DeployMode.Replicated` (the default). | Core spec |
| `labels` | The labels attached to the service on the platform, not to any of its containers. | Core spec |
| `placement` | Constraints and preferences for the platform's choice of node. | Core spec |
| `resources` | The physical resource constraints and reservations for the containers. | Core spec |
| `restart_policy` | How and whether to restart the containers when they exit. | Core spec |
| `rollback_config` | How to roll the service back after a failed update. | Core spec |
| `update_config` | How to roll out an update to the service. | Core spec |

### Deploy placement (`services.<name>.deploy.placement`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `constraints` | The properties a node must have to run the service. | Core spec |
| `preferences` | The node label values to spread tasks evenly across. | Core spec |
| `max_replicas_per_node` | The maximum number of replicas of the service on a single node. | Core spec |

### Deploy resources (`services.<name>.deploy.resources`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `limits` | The upper bound on what a container may use. | Core spec |
| `reservations` | What the platform must guarantee a container can allocate. | Core spec |

### Deploy resource limits (`services.<name>.deploy.resources.limits`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `cpus` | The number of CPU cores the container can use. | Core spec |
| `memory` | The amount of memory the container can allocate, as a compose-spec byte value such as `50M`. | Core spec |
| `pids` | The container's PID limit. | 2.3.0+ |

### Deploy resource reservations (`services.<name>.deploy.resources.reservations`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `cpus` | The number of CPU cores the container can use. | Core spec |
| `memory` | The amount of memory the container can allocate, as a compose-spec byte value such as `20M`. | Core spec |
| `pids` | The container's PID limit. | Core spec |
| `devices` | The devices to reserve. | Core spec |
| `generic_resources` | The user-defined resources to reserve. | Core spec |

### Deploy device reservation (`services.<name>.deploy.resources.reservations.devices`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `capabilities` | The capabilities the device must satisfy. | Core spec |
| `driver` | The driver to reserve the device through. | Core spec |
| `count` | The number of devices to reserve. | Core spec |
| `device_ids` | The IDs of the specific devices to reserve. | Core spec |
| `options` | Driver-specific options as key-value pairs. | Core spec |

### Deploy restart policy (`services.<name>.deploy.restart_policy`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `condition` | When a container is restarted. | Core spec |
| `delay` | How long to wait between restart attempts, as a compose-spec duration. | Core spec |
| `max_attempts` | The maximum number of restart attempts before giving up. | Core spec |
| `window` | How long to wait before deciding a restart has succeeded, as a compose-spec duration. | Core spec |

### Deploy rollback configuration (`services.<name>.deploy.rollback_config`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `parallelism` | The number of containers to roll back at a time. | Core spec |
| `delay` | The time to wait between each group's rollback, as a compose-spec duration. | Core spec |
| `failure_action` | What to do if the rollback itself fails. | Core spec |
| `monitor` | How long to monitor each task for failure after it is updated, as a compose-spec duration. | Core spec |
| `max_failure_ratio` | The failure rate to tolerate during the rollback, from `0` to `1`. | Core spec |
| `order` | The order containers are stopped and started in. | Core spec |

### Deploy update configuration (`services.<name>.deploy.update_config`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `parallelism` | The number of containers to update at a time. | Core spec |
| `delay` | The time to wait between updating each group of containers, as a compose-spec duration. | Core spec |
| `failure_action` | What to do if the update fails. | Core spec |
| `monitor` | How long to monitor each task for failure after it is updated, as a compose-spec duration. | Core spec |
| `max_failure_ratio` | The failure rate to tolerate during the update, from `0` to `1`. | Core spec |
| `order` | The order containers are stopped and started in. | Core spec |

### Credential spec (`services.<name>.credential_spec`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `config` | The name of the credential spec config to use. | Core spec |
| `file` | The path to a credential spec file. | Core spec |
| `registry` | The path to a credential spec in the Windows registry. | Core spec |

### Device mapping, long syntax (`services.<name>.devices`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `source` | The path of the device on the host. | 2.29.3+ |
| `target` | The path the device is mapped to in the container. | 2.29.3+ |
| `permissions` | The cgroup permissions for the device, a combination of `r`, `w` and `m`. | Core spec |

### GPU request (`services.<name>.gpus`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `capabilities` | The capabilities the GPU must have. | 2.30.0+ |
| `count` | The number of GPUs to use. | 2.30.0+ |
| `device_ids` | The IDs of the specific GPUs to use. | 2.30.0+ |
| `driver` | The GPU driver to use. | 2.30.0+ |
| `options` | Driver-specific options as key-value pairs. | 2.30.0+ |

### Ulimit, long syntax (`services.<name>.ulimits.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `soft` | The soft limit, the value actually enforced. | Core spec |
| `hard` | The hard limit, the maximum allowed value. | Core spec |

### Block I/O configuration (`services.<name>.blkio_config`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `weight` | The relative block I/O weight of the service, from 10 to 1000. | Core spec |
| `weight_device` | The block I/O weight for specific devices. | Core spec |
| `device_read_bps` | The read rate limits in bytes per second. | Core spec |
| `device_read_iops` | The read rate limits in operations per second. | Core spec |
| `device_write_bps` | The write rate limits in bytes per second. | Core spec |
| `device_write_iops` | The write rate limits in operations per second. | Core spec |

### Block I/O device rate limit (`services.<name>.blkio_config.device_*`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `path` | The path of the device, for example `/dev/sda`. | Core spec |
| `rate` | The rate limit, in bytes per second (for example `12mb`) or operations per second. | Core spec |

### Block I/O device weight (`services.<name>.blkio_config.weight_device`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `path` | The path of the device, for example `/dev/sda`. | Core spec |
| `weight` | The relative weight for the device, from 10 to 1000. | Core spec |

### Build, long syntax (`services.<name>.build`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`additional_contexts`](https://github.com/compose-spec/compose-spec/blob/main/build.md#additional_contexts) | The additional named build contexts, keyed by name with the location as the value. | 2.17.0+ |
| [`args`](https://github.com/compose-spec/compose-spec/blob/main/build.md#args) | The build arguments, keyed by name. | Core spec |
| [`cache_from`](https://github.com/compose-spec/compose-spec/blob/main/build.md#cache_from) | The sources to use as the image cache. | Core spec |
| [`cache_to`](https://github.com/compose-spec/compose-spec/blob/main/build.md#cache_to) | The locations to export the build cache to. | 2.4.0+ |
| [`context`](https://github.com/compose-spec/compose-spec/blob/main/build.md#context) | The path to the build context: a directory containing a Dockerfile, or a git repository URL. | Core spec |
| [`dockerfile`](https://github.com/compose-spec/compose-spec/blob/main/build.md#dockerfile) | The Dockerfile to build from, relative to the context. | Core spec |
| [`dockerfile_inline`](https://github.com/compose-spec/compose-spec/blob/main/build.md#dockerfile_inline) | The Dockerfile contents, defined inline. | 2.17.0+ |
| [`entitlements`](https://github.com/compose-spec/compose-spec/blob/main/build.md#entitlements) | The extra privileged entitlements the build is granted, for example `network.host`. | 2.27.0+ |
| [`extra_hosts`](https://github.com/compose-spec/compose-spec/blob/main/build.md#extra_hosts) | The additional hostnames added to the build containers' `/etc/hosts`, keyed by hostname with the address as the value. | Core spec |
| [`isolation`](https://github.com/compose-spec/compose-spec/blob/main/build.md#isolation) | The container isolation technology used for the build; supported values are platform-specific. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/build.md#labels) | The labels applied to the built image. | Core spec |
| [`network`](https://github.com/compose-spec/compose-spec/blob/main/build.md#network) | The network the build containers use during `RUN` instructions. | Core spec |
| [`no_cache`](https://github.com/compose-spec/compose-spec/blob/main/build.md#no_cache) | Whether to build without using the cache. | 2.4.0+ |
| [`no_cache_filter`](https://github.com/compose-spec/compose-spec/blob/main/build.md#no_cache) | The stages that are built without the cache. | 5.0.0+ |
| [`platforms`](https://github.com/compose-spec/compose-spec/blob/main/build.md#platforms) | The platforms to build the image for, for example `linux/amd64`. | 2.10.0+ |
| [`privileged`](https://github.com/compose-spec/compose-spec/blob/main/build.md#privileged) | Whether the build runs with extended privileges. | 2.15.0+ |
| [`provenance`](https://github.com/compose-spec/compose-spec/blob/main/build.md#provenance) | The provenance attestation to add to the image: `true`, `false` or a setting such as `mode=max`. | 2.39.0+ |
| [`pull`](https://github.com/compose-spec/compose-spec/blob/main/build.md#pull) | Whether to always pull newer versions of the base images. | 2.4.0+ |
| [`sbom`](https://github.com/compose-spec/compose-spec/blob/main/build.md#sbom) | The SBOM attestation to add to the image: `true`, `false` or a setting. | 2.39.0+ |
| [`secrets`](https://github.com/compose-spec/compose-spec/blob/main/build.md#secrets) | The secrets the build can access. | 2.5.0+ |
| [`shm_size`](https://github.com/compose-spec/compose-spec/blob/main/build.md#shm_size) | The size of `/dev/shm` for the build, as a compose-spec byte value such as `64m`. | Core spec |
| [`ssh`](https://github.com/compose-spec/compose-spec/blob/main/build.md#ssh) | The SSH agent sockets or keys the build can use, as `default` or `id=path`. | 2.4.0+ |
| [`tags`](https://github.com/compose-spec/compose-spec/blob/main/build.md#tags) | The extra tags to apply to the built image. | 2.5.1+ |
| [`target`](https://github.com/compose-spec/compose-spec/blob/main/build.md#target) | The Dockerfile stage to build. | Core spec |
| [`ulimits`](https://github.com/compose-spec/compose-spec/blob/main/build.md#ulimits) | The resource limits for the build containers, keyed by limit name such as `nofile`. | Core spec |

### Develop (`services.<name>.develop`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`watch`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#watch) | The rules that update the service when local files change. | 2.22.0+ |

### Develop watch rule (`services.<name>.develop.watch`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`path`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#path) | The path to watch, relative to the project directory. | 2.22.0+ |
| [`action`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#action) | What to do when a change is detected. | 2.22.0+ |
| [`target`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#target) | The path in the container that changed files are synchronised to. | 2.22.0+ |
| [`ignore`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#ignore) | The patterns of paths that do not trigger the action. | 2.22.0+ |
| [`include`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#include) | The patterns of paths that are watched. | 2.34.0+ |
| [`exec`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#exec) | The command to run in the container after synchronising. | 2.32.0+ |
| [`initial_sync`](https://github.com/compose-spec/compose-spec/blob/main/develop.md#initial_sync) | Whether to check that files in existing containers are up to date when a watch session starts. | 2.39.4+ |

### Pre-start step (`services.<name>.pre_start`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `command` | The command to run. | Core spec |
| `image` | The image for the step's container. | Core spec |
| `user` | The user to run the command as. | Core spec |
| `privileged` | Whether the command runs with extended privileges. | Core spec |
| `working_dir` | The working directory for the command. | Core spec |
| `environment` | Environment variables added to, or overriding, the service's own for this step. | Core spec |
| `per_replica` | Whether the step runs once for each replica of the service instead of once for the whole service. | Core spec |

### Lifecycle hook (`services.<name>.post_start` and `services.<name>.pre_stop`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `command` | The command to run. | 2.30.0+ |
| `user` | The user to run the command as. | 2.30.0+ |
| `privileged` | Whether the command runs with extended privileges. | 2.30.0+ |
| `working_dir` | The working directory for the command. | 2.30.0+ |
| `environment` | The environment variables for the command. | 2.30.0+ |

### Deploy generic resource (`services.<name>.deploy.resources.reservations.generic_resources`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `discrete_resource_spec` | The countable resource to reserve. | Core spec |

### Deploy discrete resource spec (`services.<name>.deploy.resources.reservations.generic_resources[].discrete_resource_spec`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `kind` | The kind of resource, for example `GPU` or `SSD`. | Core spec |
| `value` | The number of resources of this kind to reserve. | Core spec |

### Healthcheck (`services.<name>.healthcheck`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`disable`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | Whether the healthcheck set by the image is disabled. | Core spec |
| [`interval`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | The time between checks, as a compose-spec duration such as `1m30s`. | Core spec |
| [`retries`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | The number of consecutive failures before the container is considered unhealthy. | Core spec |
| [`start_interval`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | The time between checks during the start period, as a compose-spec duration. | 2.20.2+ |
| [`start_period`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | How long the container has to start before failed checks count, as a compose-spec duration. | Core spec |
| [`test`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | The command that checks the container's health. | Core spec |
| [`timeout`](https://github.com/compose-spec/compose-spec/blob/main/workload_spec.md#healthcheck) | How long a single check may run before it counts as failed, as a compose-spec duration. | Core spec |

### Service dependency, long syntax (`services.<name>.depends_on.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`condition`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#long-syntax) | When the dependency is considered satisfied. | Core spec |
| [`restart`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#long-syntax) | Whether this service is restarted when the dependency is restarted by a Compose operation. | 2.17.0+ |
| [`required`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#long-syntax) | Whether the dependency must be available. When `false`, Compose only warns if it is missing. | 2.20.0+ |

### Env file entry, long syntax (`services.<name>.env_file`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`format`](https://github.com/compose-spec/compose-spec/blob/main/container_spec.md#format) | The alternative parsing format for the file. | 2.30.0+ |

### Extends, long syntax (`services.<name>.extends`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `service` | The name of the service being referenced as a base. | Core spec |
| `file` | The Compose file the referenced service is defined in. | Core spec |

### Logging (`services.<name>.logging`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `driver` | The logging driver. | Core spec |
| `options` | Driver-specific options as key-value pairs. | Core spec |

### Port, long syntax (`services.<name>.ports`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `target` | The container port. | Core spec |
| `app_protocol` | The application protocol this port is used for, such as `http`. | 2.26.0+ |
| `host_ip` | The host IP address to bind to. | Core spec |
| `mode` | How the port is published. | Core spec |
| `name` | A human-readable name documenting the port's use. | 2.24.0+ |
| `protocol` | The port protocol. | Core spec |
| `published` | The publicly exposed port, or a range such as `8000-9000`. | Core spec |

### Service network attachment (`services.<name>.networks.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `aliases` | Alternative hostnames for the service on this network. | Core spec |
| `driver_opts` | Driver-specific options as key-value pairs. | 2.27.1+ |
| `gw_priority` | The priority for selecting this network as the default gateway. | 2.33.0+ |
| `interface_name` | The network interface name used to connect to this network. | 2.36.0+ |
| `ipv4_address` | A static IPv4 address for the container. | Core spec |
| `ipv6_address` | A static IPv6 address for the container. | Core spec |
| `link_local_ips` | Link-local IP addresses. | Core spec |
| `mac_address` | The MAC address used when connecting to this network. | 2.24.0+ |
| `priority` | The order in which Compose connects the service's containers to its networks. | Core spec |
| `use_service_name_alias` | Whether the service name is registered as an alias of the service's containers on this network. | 5.7.0+ |

### Mount, long syntax (`services.<name>.volumes`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `type` | The kind of mount. | Core spec |
| `target` | The path in the container where the mount appears. | Core spec |
| `bind` | Extra options for a bind mount. | Core spec |
| `consistency` | The consistency requirements of the mount. | Core spec |
| `image` | Extra options for an image mount. | 2.35.0+ |
| `read_only` | Whether the mount is read-only. | Core spec |
| `source` | The source of the mount. | Core spec |
| `tmpfs` | Extra options for a tmpfs mount. | Core spec |
| `volume` | Extra options for a named volume mount. | Core spec |

### Bind mount options (`services.<name>.volumes[].bind`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `create_host_path` | Whether to create a directory at the source path on the host if it does not exist. | Core spec |
| `propagation` | The propagation mode used for the bind. | Core spec |
| `recursive` | How the mounts nested under the source are bound. | 2.30.0+ |
| `selinux` | The SELinux re-labelling option. | 2.3.0+ |

### Named volume mount options (`services.<name>.volumes[].volume`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `nocopy` | Whether to disable copying data from the container when the volume is created. | Core spec |
| `subpath` | A path inside the volume to mount instead of the volume root. | 2.24.0+ |

### Tmpfs mount options (`services.<name>.volumes[].tmpfs`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `mode` | The file mode as Unix permission bits. | 2.14.0+ |
| `size` | The size of the mount, either a number of bytes or a value with a unit such as `100m`. | Core spec |

### Image mount options (`services.<name>.volumes[].image`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `subpath` | A path inside the image to mount instead of the image root. | 2.35.0+ |

### Networks, top level (`networks.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`attachable`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#attachable) | Whether standalone containers can attach to the network as well as services. | Core spec |
| [`driver`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#driver) | The network driver to use. | Core spec |
| [`driver_opts`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#driver_opts) | Driver-specific options as key-value pairs. | Core spec |
| [`enable_ipv4`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#enable_ipv4) | Whether IPv4 address assignment is enabled. | 2.33.1+ |
| [`enable_ipv6`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#enable_ipv6) | Whether IPv6 address assignment is enabled. | Core spec |
| [`external`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#external) | Whether the network's lifecycle is managed outside this application. | Core spec |
| [`internal`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#internal) | Whether the network is isolated from the outside world. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#labels) | The labels attached to the network. | Core spec |
| [`ipam`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#ipam) | A custom IP address management configuration. | Core spec |
| [`name`](https://github.com/compose-spec/compose-spec/blob/main/06-networks.md#name) | The actual Docker network name to use, overriding the default name generated from the project name and the key this network is defined under. | Core spec |

### IPAM (`networks.<name>.ipam`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `config` | The address pools. | Core spec |
| `driver` | A custom IPAM driver. | Core spec |
| `options` | Driver-specific options as key-value pairs. | Core spec |

### IPAM address pool (`networks.<name>.ipam.config`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `aux_addresses` | Auxiliary addresses used by the network driver, as a mapping from hostname to IP address. | Core spec |
| `gateway` | The IPv4 or IPv6 gateway for the subnet. | Core spec |
| `ip_range` | The range of addresses from which container addresses are allocated, in CIDR format. | Core spec |
| `subnet` | The subnet in CIDR format. | Core spec |

### Volumes, top level (`volumes.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`driver`](https://github.com/compose-spec/compose-spec/blob/main/07-volumes.md#driver) | The volume driver to use. | Core spec |
| [`driver_opts`](https://github.com/compose-spec/compose-spec/blob/main/07-volumes.md#driver_opts) | Driver-specific options as key-value pairs. | Core spec |
| [`external`](https://github.com/compose-spec/compose-spec/blob/main/07-volumes.md#external) | Whether the volume's lifecycle is managed outside this application. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/07-volumes.md#labels) | The labels attached to the volume. | Core spec |
| [`name`](https://github.com/compose-spec/compose-spec/blob/main/07-volumes.md#name) | The actual Docker volume name to use, overriding the default name generated from the project name and the key this volume is defined under. | Core spec |

### Service secret reference, long syntax (`services.<name>.secrets`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `source` | The name of the secret as defined in the top-level `secrets` section. | Core spec |
| `target` | The name of the file mounted under `/run/secrets/` in the container, or an absolute path for an alternate location. Defaults to the source name if not set. | Core spec |
| `uid` | The numeric user ID that owns the mounted file. | Core spec |
| `gid` | The numeric group ID that owns the mounted file. | Core spec |
| `mode` | The permissions of the mounted file, in octal notation. | Core spec |

### Secrets, top level (`secrets.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`file`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The path of the file whose contents become the secret. | Core spec |
| [`environment`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The name of the environment variable whose value becomes the secret. | 2.6.0+ |
| [`external`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | Whether this secret has already been created outside Compose. | Core spec |
| [`name`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The actual name of the secret object to look up, overriding the default name generated from the project name and the key this secret is defined under. | Core spec |
| [`driver`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The driver that provides this secret. | Core spec |
| [`driver_opts`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | Driver-specific options as key-value pairs. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The labels attached to the secret. | Core spec |
| [`template_driver`](https://github.com/compose-spec/compose-spec/blob/main/09-secrets.md) | The driver used to template the secret's value. | Core spec |

### Service config reference, long syntax (`services.<name>.configs`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `source` | The name of the config as defined in the top-level `configs` section. | Core spec |
| `target` | The path and name of the file mounted in the container. Defaults to `/<source>` if not set. | Core spec |
| `uid` | The numeric user ID that owns the mounted file. | Core spec |
| `gid` | The numeric group ID that owns the mounted file. | Core spec |
| `mode` | The permissions of the mounted file, in octal notation. | Core spec |

### Configs, top level (`configs.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| [`file`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The path of the file whose contents become the config. | Core spec |
| [`environment`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The name of the environment variable whose value becomes the config. | Core spec |
| [`content`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The inline text that becomes the config. | 2.23.1+ |
| [`external`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | Whether this config has already been created outside Compose. | Core spec |
| [`name`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The actual name of the config object to look up, overriding the default name generated from the project name and the key this config is defined under. | Core spec |
| [`labels`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The labels attached to the config. | Core spec |
| [`template_driver`](https://github.com/compose-spec/compose-spec/blob/main/08-configs.md) | The driver used to template the config's value. | Core spec |

### Service model reference (`services.<name>.models.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `endpoint_var` | The environment variable set to the model's endpoint. | 2.38.0+ |
| `model_var` | The environment variable set to the model's name. | 2.38.1+ |

### Models, top level (`models.<name>`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `name` | A custom name for this model. | 2.38.0+ |
| `model` | The language model to run, for example `ai/smollm2`. | 2.38.0+ |
| `context_size` | The context window size of the model. | 2.38.0+ |
| `runtime_flags` | Raw flags passed to the inference engine. | 2.38.0+ |

### Service provider (`services.<name>.provider`)

| Property | Description | Since Compose |
| :--- | :--- | :--- |
| `type` | The external component Compose uses to set up and tear down the service. | 2.36.0+ |
| `options` | Provider-specific options, each with one or more values. | 2.36.0+ |

<!-- supported-properties:end -->

Not listed here yet? Check the [milestones](https://github.com/seanzi86/DockerComposeFluent/milestones) for
what's planned, or [open an issue](https://github.com/seanzi86/DockerComposeFluent/issues/new).
