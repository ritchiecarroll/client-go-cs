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

using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжNodeAllocatableMappedResourcesApplyConfiguration = variadic<ж<v1_package.NodeAllocatableMappedResourcesApplyConfiguration>>;
using ꓸꓸꓸжNodeAllocatableOverheadResourcesApplyConfiguration = variadic<ж<v1_package.NodeAllocatableOverheadResourcesApplyConfiguration>>;

partial class v1_package {

partial struct NodeAllocatableResourceClaimStatusApplyConfiguration {
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty"`*/
    public slice<@string> Containers; /*`json:"containers,omitempty"`*/
    public slice<NodeAllocatableMappedResourcesApplyConfiguration> Mapping; /*`json:"mapping,omitempty"`*/
    public slice<NodeAllocatableOverheadResourcesApplyConfiguration> Overhead; /*`json:"overhead,omitempty"`*/
}

public static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> NodeAllocatableResourceClaimStatus() {
    return Ꮡ(new NodeAllocatableResourceClaimStatusApplyConfiguration());
}

internal static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithResourceClaimName⁔(/*this*/ ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceClaimName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithContainers⁔(/*this*/ ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Containers = append(b.Containers, values[i]);
    }
    return Ꮡb;
}

internal static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithMapping⁔(/*this*/ ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableMappedResourcesApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMapping");
        }
        b.Mapping = append(b.Mapping, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeAllocatableResourceClaimStatusApplyConfiguration> WithOverhead⁔(/*this*/ ж<NodeAllocatableResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжNodeAllocatableOverheadResourcesApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOverhead");
        }
        b.Overhead = append(b.Overhead, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
