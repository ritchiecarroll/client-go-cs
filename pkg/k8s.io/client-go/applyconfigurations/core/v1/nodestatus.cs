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
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸUniqueVolumeName = variadic<global::go.k8s.io.api.core.v1_package.UniqueVolumeName>;
using ꓸꓸꓸжAttachedVolumeApplyConfiguration = variadic<ж<v1_package.AttachedVolumeApplyConfiguration>>;
using ꓸꓸꓸжContainerImageApplyConfiguration = variadic<ж<v1_package.ContainerImageApplyConfiguration>>;
using ꓸꓸꓸжNodeAddressApplyConfiguration = variadic<ж<v1_package.NodeAddressApplyConfiguration>>;
using ꓸꓸꓸжNodeConditionApplyConfiguration = variadic<ж<v1_package.NodeConditionApplyConfiguration>>;
using ꓸꓸꓸжNodeRuntimeHandlerApplyConfiguration = variadic<ж<v1_package.NodeRuntimeHandlerApplyConfiguration>>;

partial class v1_package {

partial struct NodeStatusApplyConfiguration {
    public ж<corev1.ResourceList> Capacity; /*`json:"capacity,omitempty"`*/
    public ж<corev1.ResourceList> Allocatable; /*`json:"allocatable,omitempty"`*/
    public ж<corev1.NodePhase> Phase; /*`json:"phase,omitempty"`*/
    public slice<NodeConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public slice<NodeAddressApplyConfiguration> Addresses; /*`json:"addresses,omitempty"`*/
    public ж<NodeDaemonEndpointsApplyConfiguration> DaemonEndpoints; /*`json:"daemonEndpoints,omitempty"`*/
    public ж<NodeSystemInfoApplyConfiguration> NodeInfo; /*`json:"nodeInfo,omitempty"`*/
    public slice<ContainerImageApplyConfiguration> Images; /*`json:"images,omitempty"`*/
    public slice<corev1.UniqueVolumeName> VolumesInUse; /*`json:"volumesInUse,omitempty"`*/
    public slice<AttachedVolumeApplyConfiguration> VolumesAttached; /*`json:"volumesAttached,omitempty"`*/
    public ж<NodeConfigStatusApplyConfiguration> Config; /*`json:"config,omitempty"`*/
    public slice<NodeRuntimeHandlerApplyConfiguration> RuntimeHandlers; /*`json:"runtimeHandlers,omitempty"`*/
    public ж<NodeFeaturesApplyConfiguration> Features; /*`json:"features,omitempty"`*/
    public slice<@string> DeclaredFeatures; /*`json:"declaredFeatures,omitempty"`*/
}

public static ж<NodeStatusApplyConfiguration> NodeStatus() {
    return Ꮡ(new NodeStatusApplyConfiguration());
}

internal static ж<NodeStatusApplyConfiguration> WithCapacity⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Capacity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithAllocatable⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Allocatable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithPhase⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, corev1.NodePhase valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Phase = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeConditionApplyConfiguration valuesʗp) {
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

internal static ж<NodeStatusApplyConfiguration> WithAddresses⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAddressApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithAddresses");
        }
        b.Addresses = append(b.Addresses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithDaemonEndpoints⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeDaemonEndpointsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DaemonEndpoints = value;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithNodeInfo⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeSystemInfoApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeInfo = value;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithImages⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжContainerImageApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithImages");
        }
        b.Images = append(b.Images, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithVolumesInUse⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸUniqueVolumeName valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.VolumesInUse = append(b.VolumesInUse, values[i]);
    }
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithVolumesAttached⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжAttachedVolumeApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithVolumesAttached");
        }
        b.VolumesAttached = append(b.VolumesAttached, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithConfig⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeConfigStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Config = value;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithRuntimeHandlers⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeRuntimeHandlerApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRuntimeHandlers");
        }
        b.RuntimeHandlers = append(b.RuntimeHandlers, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithFeatures⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, ж<NodeFeaturesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Features = value;
    return Ꮡb;
}

internal static ж<NodeStatusApplyConfiguration> WithDeclaredFeatures⁔(/*this*/ ж<NodeStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.DeclaredFeatures = append(b.DeclaredFeatures, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
