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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using ꓸꓸꓸv1beta2ꓸSkipNodeOperation = variadic<global::go.k8s.io.api.resource.v1beta2_package.SkipNodeOperation>;
using ꓸꓸꓸжCounterSetApplyConfiguration = variadic<ж<v1beta2_package.CounterSetApplyConfiguration>>;
using ꓸꓸꓸжDeviceApplyConfiguration = variadic<ж<v1beta2_package.DeviceApplyConfiguration>>;

partial class v1beta2_package {

partial struct ResourceSliceSpecApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<ResourcePoolApplyConfiguration> Pool; /*`json:"pool,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<v1.NodeSelectorApplyConfiguration> NodeSelector; /*`json:"nodeSelector,omitempty"`*/
    public ж<bool> AllNodes; /*`json:"allNodes,omitempty"`*/
    public slice<DeviceApplyConfiguration> Devices; /*`json:"devices,omitempty"`*/
    public ж<bool> PerDeviceNodeSelection; /*`json:"perDeviceNodeSelection,omitempty"`*/
    public slice<CounterSetApplyConfiguration> SharedCounters; /*`json:"sharedCounters,omitempty"`*/
    public ж<resourcev1beta2.FullyQualifiedName> PartitionTypeAttribute; /*`json:"partitionTypeAttribute,omitempty"`*/
    public slice<resourcev1beta2.SkipNodeOperation> SkipNodeOperations; /*`json:"skipNodeOperations,omitempty"`*/
}

public static ж<ResourceSliceSpecApplyConfiguration> ResourceSliceSpec() {
    return Ꮡ(new ResourceSliceSpecApplyConfiguration());
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithDriver⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithPool⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, ж<ResourcePoolApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Pool = value;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithNodeName⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithNodeSelector⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, ж<v1.NodeSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeSelector = value;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithAllNodes⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllNodes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithDevices⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithDevices");
        }
        b.Devices = append(b.Devices, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithPerDeviceNodeSelection⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PerDeviceNodeSelection = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithSharedCounters⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжCounterSetApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSharedCounters");
        }
        b.SharedCounters = append(b.SharedCounters, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithPartitionTypeAttribute⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, resourcev1beta2.FullyQualifiedName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PartitionTypeAttribute = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceSliceSpecApplyConfiguration> WithSkipNodeOperations⁔(/*this*/ ж<ResourceSliceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta2ꓸSkipNodeOperation valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.SkipNodeOperations = append(b.SkipNodeOperations, values[i]);
    }
    return Ꮡb;
}

} // end v1beta2_package
