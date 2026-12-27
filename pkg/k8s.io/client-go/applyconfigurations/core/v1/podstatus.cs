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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸжContainerStatusApplyConfiguration = variadic<ж<v1_package.ContainerStatusApplyConfiguration>>;
using ꓸꓸꓸжHostIPApplyConfiguration = variadic<ж<v1_package.HostIPApplyConfiguration>>;
using ꓸꓸꓸжNodeAllocatableResourceClaimStatusApplyConfiguration = variadic<ж<v1_package.NodeAllocatableResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжPodConditionApplyConfiguration = variadic<ж<v1_package.PodConditionApplyConfiguration>>;
using ꓸꓸꓸжPodIPApplyConfiguration = variadic<ж<v1_package.PodIPApplyConfiguration>>;
using ꓸꓸꓸжPodResourceClaimStatusApplyConfiguration = variadic<ж<v1_package.PodResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжPodVolumeHealthApplyConfiguration = variadic<ж<v1_package.PodVolumeHealthApplyConfiguration>>;

partial class v1_package {

partial struct PodStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<corev1.PodPhase> Phase; /*`json:"phase,omitempty"`*/
    public slice<PodConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> NominatedNodeName; /*`json:"nominatedNodeName,omitempty"`*/
    public ж<@string> HostIP; /*`json:"hostIP,omitempty"`*/
    public slice<HostIPApplyConfiguration> HostIPs; /*`json:"hostIPs,omitempty"`*/
    public ж<@string> PodIP; /*`json:"podIP,omitempty"`*/
    public slice<PodIPApplyConfiguration> PodIPs; /*`json:"podIPs,omitempty"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty"`*/
    public slice<ContainerStatusApplyConfiguration> InitContainerStatuses; /*`json:"initContainerStatuses,omitempty"`*/
    public slice<ContainerStatusApplyConfiguration> ContainerStatuses; /*`json:"containerStatuses,omitempty"`*/
    public ж<corev1.PodQOSClass> QOSClass; /*`json:"qosClass,omitempty"`*/
    public slice<ContainerStatusApplyConfiguration> EphemeralContainerStatuses; /*`json:"ephemeralContainerStatuses,omitempty"`*/
    public ж<corev1.PodResizeStatus> Resize; /*`json:"resize,omitempty"`*/
    public slice<PodResourceClaimStatusApplyConfiguration> ResourceClaimStatuses; /*`json:"resourceClaimStatuses,omitempty"`*/
    public ж<PodExtendedResourceClaimStatusApplyConfiguration> ExtendedResourceClaimStatus; /*`json:"extendedResourceClaimStatus,omitempty"`*/
    public ж<corev1.ResourceList> AllocatedResources; /*`json:"allocatedResources,omitempty"`*/
    public ж<ResourceRequirementsApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
    public slice<NodeAllocatableResourceClaimStatusApplyConfiguration> NodeAllocatableResourceClaimStatuses; /*`json:"nodeAllocatableResourceClaimStatuses,omitempty"`*/
    public slice<PodVolumeHealthApplyConfiguration> VolumeHealth; /*`json:"volumeHealth,omitempty"`*/
}

public static ж<PodStatusApplyConfiguration> PodStatus() {
    return Ꮡ(new PodStatusApplyConfiguration());
}

internal static ж<PodStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithPhase⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodPhase valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Phase = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithMessage⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithReason⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithNominatedNodeName⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NominatedNodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithHostIP⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostIP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithHostIPs⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжHostIPApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithHostIPs");
        }
        b.HostIPs = append(b.HostIPs, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithPodIP⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodIP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithPodIPs⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodIPApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPodIPs");
        }
        b.PodIPs = append(b.PodIPs, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithStartTime⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithInitContainerStatuses⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithInitContainerStatuses");
        }
        b.InitContainerStatuses = append(b.InitContainerStatuses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithContainerStatuses⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithContainerStatuses");
        }
        b.ContainerStatuses = append(b.ContainerStatuses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithQOSClass⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodQOSClass valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.QOSClass = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithEphemeralContainerStatuses⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEphemeralContainerStatuses");
        }
        b.EphemeralContainerStatuses = append(b.EphemeralContainerStatuses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithResize⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, corev1.PodResizeStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Resize = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithResourceClaimStatuses⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodResourceClaimStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResourceClaimStatuses");
        }
        b.ResourceClaimStatuses = append(b.ResourceClaimStatuses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithExtendedResourceClaimStatus⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, ж<PodExtendedResourceClaimStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ExtendedResourceClaimStatus = value;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithAllocatedResources⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocatedResources = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithResources⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, ж<ResourceRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resources = value;
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithNodeAllocatableResourceClaimStatuses⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableResourceClaimStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithNodeAllocatableResourceClaimStatuses");
        }
        b.NodeAllocatableResourceClaimStatuses = append(b.NodeAllocatableResourceClaimStatuses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodStatusApplyConfiguration> WithVolumeHealth⁔(/*this*/ ж<PodStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodVolumeHealthApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumeHealth");
        }
        b.VolumeHealth = append(b.VolumeHealth, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
