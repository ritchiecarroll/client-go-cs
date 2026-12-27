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

using resourcev1beta1 = global::go.k8s.io.api.resource.v1beta1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1beta1 = global::go.k8s.io.api.resource.v1beta1_package;

partial class v1beta1_package {

partial struct NodeAllocatableMappingApplyConfiguration {
    public ж<resourcev1beta1.QualifiedName> CapacityKey; /*`json:"capacityKey,omitempty"`*/
    public ж<resource.Quantity> CapacityMultiplier; /*`json:"capacityMultiplier,omitempty"`*/
    public ж<resource.Quantity> DeviceMultiplier; /*`json:"deviceMultiplier,omitempty"`*/
}

public static ж<NodeAllocatableMappingApplyConfiguration> NodeAllocatableMapping() {
    return Ꮡ(new NodeAllocatableMappingApplyConfiguration());
}

internal static ж<NodeAllocatableMappingApplyConfiguration> WithCapacityKey⁔(/*this*/ ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resourcev1beta1.QualifiedName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CapacityKey = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeAllocatableMappingApplyConfiguration> WithCapacityMultiplier⁔(/*this*/ ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CapacityMultiplier = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeAllocatableMappingApplyConfiguration> WithDeviceMultiplier⁔(/*this*/ ж<NodeAllocatableMappingApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeviceMultiplier = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
