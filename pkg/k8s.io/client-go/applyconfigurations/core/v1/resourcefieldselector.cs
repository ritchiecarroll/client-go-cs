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

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1_package {

partial struct ResourceFieldSelectorApplyConfiguration {
    public ж<@string> ContainerName; /*`json:"containerName,omitempty"`*/
    public ж<@string> Resource; /*`json:"resource,omitempty"`*/
    public ж<resource.Quantity> Divisor; /*`json:"divisor,omitempty"`*/
}

public static ж<ResourceFieldSelectorApplyConfiguration> ResourceFieldSelector() {
    return Ꮡ(new ResourceFieldSelectorApplyConfiguration());
}

internal static ж<ResourceFieldSelectorApplyConfiguration> WithContainerName⁔(/*this*/ ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceFieldSelectorApplyConfiguration> WithResource⁔(/*this*/ ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Resource = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceFieldSelectorApplyConfiguration> WithDivisor⁔(/*this*/ ж<ResourceFieldSelectorApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Divisor = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
