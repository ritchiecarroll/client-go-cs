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

using corev1 = global::go.k8s.io.api.core.v1_package;
using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжDeviceCounterConsumptionApplyConfiguration = variadic<ж<v1beta1_package.DeviceCounterConsumptionApplyConfiguration>>;
using ꓸꓸꓸжDeviceTaintApplyConfiguration = variadic<ж<v1beta1_package.DeviceTaintApplyConfiguration>>;

partial class v1beta1_package {

partial struct BasicDeviceApplyConfiguration {
    public map<resourcev1beta1.QualifiedName, DeviceAttributeApplyConfiguration> Attributes; /*`json:"attributes,omitempty"`*/
    public map<resourcev1beta1.QualifiedName, DeviceCapacityApplyConfiguration> Capacity; /*`json:"capacity,omitempty"`*/
    public slice<DeviceCounterConsumptionApplyConfiguration> ConsumesCounters; /*`json:"consumesCounters,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<v1.NodeSelectorApplyConfiguration> NodeSelector; /*`json:"nodeSelector,omitempty"`*/
    public ж<bool> AllNodes; /*`json:"allNodes,omitempty"`*/
    public slice<DeviceTaintApplyConfiguration> Taints; /*`json:"taints,omitempty"`*/
    public ж<bool> BindsToNode; /*`json:"bindsToNode,omitempty"`*/
    public slice<@string> BindingConditions; /*`json:"bindingConditions,omitempty"`*/
    public slice<@string> BindingFailureConditions; /*`json:"bindingFailureConditions,omitempty"`*/
    public ж<bool> AllowMultipleAllocations; /*`json:"allowMultipleAllocations,omitempty"`*/
    public map<corev1.ResourceName, NodeAllocatableResourceApplyConfiguration> NodeAllocatableResources; /*`json:"nodeAllocatableResources,omitempty"`*/
}

public static ж<BasicDeviceApplyConfiguration> BasicDevice() {
    return Ꮡ(new BasicDeviceApplyConfiguration());
}

internal static ж<BasicDeviceApplyConfiguration> WithAttributes⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, map<resourcev1beta1.QualifiedName, DeviceAttributeApplyConfiguration> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Attributes == nil && len(entries) > 0) {
        b.Attributes = new map<resourcev1beta1.QualifiedName, DeviceAttributeApplyConfiguration>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Attributes[k] = v;
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithCapacity⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, map<resourcev1beta1.QualifiedName, DeviceCapacityApplyConfiguration> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Capacity == nil && len(entries) > 0) {
        b.Capacity = new map<resourcev1beta1.QualifiedName, DeviceCapacityApplyConfiguration>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Capacity[k] = v;
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithConsumesCounters⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceCounterConsumptionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConsumesCounters");
        }
        b.ConsumesCounters = append(b.ConsumesCounters, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithNodeName⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithNodeSelector⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, ж<v1.NodeSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeSelector = value;
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithAllNodes⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllNodes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithTaints⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTaintApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTaints");
        }
        b.Taints = append(b.Taints, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithBindsToNode⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BindsToNode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithBindingConditions⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BindingConditions = append(b.BindingConditions, values[i]);
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithBindingFailureConditions⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.BindingFailureConditions = append(b.BindingFailureConditions, values[i]);
    }
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithAllowMultipleAllocations⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllowMultipleAllocations = Ꮡvalue;
    return Ꮡb;
}

internal static ж<BasicDeviceApplyConfiguration> WithNodeAllocatableResources⁔(/*this*/ ж<BasicDeviceApplyConfiguration> Ꮡb, map<corev1.ResourceName, NodeAllocatableResourceApplyConfiguration> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.NodeAllocatableResources == nil && len(entries) > 0) {
        b.NodeAllocatableResources = new map<corev1.ResourceName, NodeAllocatableResourceApplyConfiguration>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.NodeAllocatableResources[k] = v;
    }
    return Ꮡb;
}

} // end v1beta1_package
