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

partial class v1beta1_package {

partial struct NodeAllocatableResourceApplyConfiguration {
    public ж<NodeAllocatableMappingApplyConfiguration> Mapping; /*`json:"mapping,omitempty"`*/
    public ж<NodeAllocatableOverheadApplyConfiguration> Overhead; /*`json:"overhead,omitempty"`*/
}

public static ж<NodeAllocatableResourceApplyConfiguration> NodeAllocatableResource() {
    return Ꮡ(new NodeAllocatableResourceApplyConfiguration());
}

internal static ж<NodeAllocatableResourceApplyConfiguration> WithMapping⁔(/*this*/ ж<NodeAllocatableResourceApplyConfiguration> Ꮡb, ж<NodeAllocatableMappingApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Mapping = value;
    return Ꮡb;
}

internal static ж<NodeAllocatableResourceApplyConfiguration> WithOverhead⁔(/*this*/ ж<NodeAllocatableResourceApplyConfiguration> Ꮡb, ж<NodeAllocatableOverheadApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Overhead = value;
    return Ꮡb;
}

} // end v1beta1_package
