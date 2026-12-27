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

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1beta1_package {

partial struct NodeAllocatableOverheadApplyConfiguration {
    public ж<resource.Quantity> PerPod; /*`json:"perPod,omitempty"`*/
    public ж<resource.Quantity> PerContainer; /*`json:"perContainer,omitempty"`*/
}

public static ж<NodeAllocatableOverheadApplyConfiguration> NodeAllocatableOverhead() {
    return Ꮡ(new NodeAllocatableOverheadApplyConfiguration());
}

internal static ж<NodeAllocatableOverheadApplyConfiguration> WithPerPod⁔(/*this*/ ж<NodeAllocatableOverheadApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PerPod = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeAllocatableOverheadApplyConfiguration> WithPerContainer⁔(/*this*/ ж<NodeAllocatableOverheadApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PerContainer = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
