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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;

partial class v1_package {

partial struct AllocationResultApplyConfiguration {
    public ж<DeviceAllocationResultApplyConfiguration> Devices; /*`json:"devices,omitempty"`*/
    public ж<corev1.NodeSelectorApplyConfiguration> NodeSelector; /*`json:"nodeSelector,omitempty"`*/
    public ж<metav1.Time> AllocationTimestamp; /*`json:"allocationTimestamp,omitempty"`*/
}

public static ж<AllocationResultApplyConfiguration> AllocationResult() {
    return Ꮡ(new AllocationResultApplyConfiguration());
}

internal static ж<AllocationResultApplyConfiguration> WithDevices⁔(/*this*/ ж<AllocationResultApplyConfiguration> Ꮡb, ж<DeviceAllocationResultApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Devices = value;
    return Ꮡb;
}

internal static ж<AllocationResultApplyConfiguration> WithNodeSelector⁔(/*this*/ ж<AllocationResultApplyConfiguration> Ꮡb, ж<corev1.NodeSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeSelector = value;
    return Ꮡb;
}

internal static ж<AllocationResultApplyConfiguration> WithAllocationTimestamp⁔(/*this*/ ж<AllocationResultApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocationTimestamp = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
