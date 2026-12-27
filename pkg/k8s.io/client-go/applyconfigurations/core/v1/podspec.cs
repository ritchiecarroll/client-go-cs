/*
Copyright The Kubernetes Authors.

Licensed under the Apache License, Version 2.0 (the "License");
you may not use this file except in compliance with the License.
You may obtain a copy of the License at

    http://www.apache.org/licenses/LICENSE-2.0

Unless required by applicable law or agreed to in writing, software
distributed under the License is distributed on an "AS IS" BASIS,
WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
See the License for the specific language governing permissions and
limitations under the License.
*/

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸжContainerApplyConfiguration = variadic<ж<v1_package.ContainerApplyConfiguration>>;
using ꓸꓸꓸжEphemeralContainerApplyConfiguration = variadic<ж<v1_package.EphemeralContainerApplyConfiguration>>;
using ꓸꓸꓸжEvictionResponderApplyConfiguration = variadic<ж<v1_package.EvictionResponderApplyConfiguration>>;
using ꓸꓸꓸжHostAliasApplyConfiguration = variadic<ж<v1_package.HostAliasApplyConfiguration>>;
using ꓸꓸꓸжLocalObjectReferenceApplyConfiguration = variadic<ж<v1_package.LocalObjectReferenceApplyConfiguration>>;
using ꓸꓸꓸжPodReadinessGateApplyConfiguration = variadic<ж<v1_package.PodReadinessGateApplyConfiguration>>;
using ꓸꓸꓸжPodResourceClaimApplyConfiguration = variadic<ж<v1_package.PodResourceClaimApplyConfiguration>>;
using ꓸꓸꓸжPodSchedulingGateApplyConfiguration = variadic<ж<v1_package.PodSchedulingGateApplyConfiguration>>;
using ꓸꓸꓸжTolerationApplyConfiguration = variadic<ж<v1_package.TolerationApplyConfiguration>>;
using ꓸꓸꓸжTopologySpreadConstraintApplyConfiguration = variadic<ж<v1_package.TopologySpreadConstraintApplyConfiguration>>;
using ꓸꓸꓸжVolumeApplyConfiguration = variadic<ж<v1_package.VolumeApplyConfiguration>>;

partial class v1_package {

partial struct PodSpecApplyConfiguration {
    public slice<VolumeApplyConfiguration> Volumes; /*`json:"volumes,omitempty"`*/
    public slice<ContainerApplyConfiguration> InitContainers; /*`json:"initContainers,omitempty"`*/
    public slice<ContainerApplyConfiguration> Containers; /*`json:"containers,omitempty"`*/
    public slice<EphemeralContainerApplyConfiguration> EphemeralContainers; /*`json:"ephemeralContainers,omitempty"`*/
    public ж<corev1.RestartPolicy> RestartPolicy; /*`json:"restartPolicy,omitempty"`*/
    public ж<int64> TerminationGracePeriodSeconds; /*`json:"terminationGracePeriodSeconds,omitempty"`*/
    public ж<int64> ActiveDeadlineSeconds; /*`json:"activeDeadlineSeconds,omitempty"`*/
    public ж<corev1.DNSPolicy> DNSPolicy; /*`json:"dnsPolicy,omitempty"`*/
    public map<@string, @string> NodeSelector; /*`json:"nodeSelector,omitempty"`*/
    public ж<@string> ServiceAccountName; /*`json:"serviceAccountName,omitempty"`*/
    public ж<@string> DeprecatedServiceAccount; /*`json:"serviceAccount,omitempty"`*/
    public ж<bool> AutomountServiceAccountToken; /*`json:"automountServiceAccountToken,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<bool> HostNetwork; /*`json:"hostNetwork,omitempty"`*/
    public ж<bool> HostPID; /*`json:"hostPID,omitempty"`*/
    public ж<bool> HostIPC; /*`json:"hostIPC,omitempty"`*/
    public ж<bool> ShareProcessNamespace; /*`json:"shareProcessNamespace,omitempty"`*/
    public ж<PodSecurityContextApplyConfiguration> SecurityContext; /*`json:"securityContext,omitempty"`*/
    public slice<LocalObjectReferenceApplyConfiguration> ImagePullSecrets; /*`json:"imagePullSecrets,omitempty"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty"`*/
    public ж<@string> Subdomain; /*`json:"subdomain,omitempty"`*/
    public ж<AffinityApplyConfiguration> Affinity; /*`json:"affinity,omitempty"`*/
    public ж<@string> SchedulerName; /*`json:"schedulerName,omitempty"`*/
    public slice<TolerationApplyConfiguration> Tolerations; /*`json:"tolerations,omitempty"`*/
    public slice<HostAliasApplyConfiguration> HostAliases; /*`json:"hostAliases,omitempty"`*/
    public ж<@string> PriorityClassName; /*`json:"priorityClassName,omitempty"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty"`*/
    public ж<PodDNSConfigApplyConfiguration> DNSConfig; /*`json:"dnsConfig,omitempty"`*/
    public slice<PodReadinessGateApplyConfiguration> ReadinessGates; /*`json:"readinessGates,omitempty"`*/
    public ж<@string> RuntimeClassName; /*`json:"runtimeClassName,omitempty"`*/
    public ж<bool> EnableServiceLinks; /*`json:"enableServiceLinks,omitempty"`*/
    public ж<corev1.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty"`*/
    public ж<corev1.ResourceList> Overhead; /*`json:"overhead,omitempty"`*/
    public slice<TopologySpreadConstraintApplyConfiguration> TopologySpreadConstraints; /*`json:"topologySpreadConstraints,omitempty"`*/
    public ж<bool> SetHostnameAsFQDN; /*`json:"setHostnameAsFQDN,omitempty"`*/
    public ж<PodOSApplyConfiguration> OS; /*`json:"os,omitempty"`*/
    public ж<bool> HostUsers; /*`json:"hostUsers,omitempty"`*/
    public slice<PodSchedulingGateApplyConfiguration> SchedulingGates; /*`json:"schedulingGates,omitempty"`*/
    public slice<PodResourceClaimApplyConfiguration> ResourceClaims; /*`json:"resourceClaims,omitempty"`*/
    public ж<ResourceRequirementsApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
    public ж<@string> HostnameOverride; /*`json:"hostnameOverride,omitempty"`*/
    public ж<PodSchedulingGroupApplyConfiguration> SchedulingGroup; /*`json:"schedulingGroup,omitempty"`*/
    public slice<EvictionResponderApplyConfiguration> EvictionResponders; /*`json:"evictionResponders,omitempty"`*/
}

public static ж<PodSpecApplyConfiguration> PodSpec() {
    return Ꮡ(new PodSpecApplyConfiguration());
}

internal static ж<PodSpecApplyConfiguration> WithVolumes⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumes");
        }
        b.Volumes = append(b.Volumes, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithInitContainers⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithInitContainers");
        }
        b.InitContainers = append(b.InitContainers, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithContainers⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithContainers");
        }
        b.Containers = append(b.Containers, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithEphemeralContainers⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжEphemeralContainerApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEphemeralContainers");
        }
        b.EphemeralContainers = append(b.EphemeralContainers, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithRestartPolicy⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, corev1.RestartPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RestartPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithTerminationGracePeriodSeconds⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminationGracePeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithActiveDeadlineSeconds⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ActiveDeadlineSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithDNSPolicy⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, corev1.DNSPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DNSPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithNodeSelector⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.NodeSelector == nil && len(entries) > 0) {
        b.NodeSelector = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.NodeSelector[k] = v;
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithServiceAccountName⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceAccountName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithDeprecatedServiceAccount⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeprecatedServiceAccount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithAutomountServiceAccountToken⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AutomountServiceAccountToken = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithNodeName⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostNetwork⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostNetwork = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostPID⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostPID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostIPC⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostIPC = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithShareProcessNamespace⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ShareProcessNamespace = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSecurityContext⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<PodSecurityContextApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SecurityContext = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithImagePullSecrets⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжLocalObjectReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithImagePullSecrets");
        }
        b.ImagePullSecrets = append(b.ImagePullSecrets, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostname⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hostname = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSubdomain⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Subdomain = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithAffinity⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<AffinityApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Affinity = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSchedulerName⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SchedulerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithTolerations⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTolerationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTolerations");
        }
        b.Tolerations = append(b.Tolerations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostAliases⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжHostAliasApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithHostAliases");
        }
        b.HostAliases = append(b.HostAliases, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithPriorityClassName⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PriorityClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithPriority⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Priority = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithDNSConfig⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<PodDNSConfigApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DNSConfig = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithReadinessGates⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodReadinessGateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithReadinessGates");
        }
        b.ReadinessGates = append(b.ReadinessGates, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithRuntimeClassName⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RuntimeClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithEnableServiceLinks⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EnableServiceLinks = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithPreemptionPolicy⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, corev1.PreemptionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreemptionPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithOverhead⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Overhead = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithTopologySpreadConstraints⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologySpreadConstraintApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTopologySpreadConstraints");
        }
        b.TopologySpreadConstraints = append(b.TopologySpreadConstraints, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSetHostnameAsFQDN⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SetHostnameAsFQDN = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithOS⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<PodOSApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.OS = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostUsers⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostUsers = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSchedulingGates⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodSchedulingGateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSchedulingGates");
        }
        b.SchedulingGates = append(b.SchedulingGates, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithResourceClaims⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodResourceClaimApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResourceClaims");
        }
        b.ResourceClaims = append(b.ResourceClaims, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithResources⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resources = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithHostnameOverride⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostnameOverride = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithSchedulingGroup⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, ж<PodSchedulingGroupApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingGroup = value;
    return Ꮡb;
}

internal static ж<PodSpecApplyConfiguration> WithEvictionResponders⁔(/*this*/ ж<PodSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжEvictionResponderApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEvictionResponders");
        }
        b.EvictionResponders = append(b.EvictionResponders, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
