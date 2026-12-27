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
using ꓸꓸꓸжResourceHealthApplyConfiguration = variadic<ж<v1_package.ResourceHealthApplyConfiguration>>;

partial class v1_package {

partial struct ResourceStatusApplyConfiguration {
    public ж<corev1.ResourceName> Name; /*`json:"name,omitempty"`*/
    public slice<ResourceHealthApplyConfiguration> Resources; /*`json:"resources,omitempty"`*/
}

public static ж<ResourceStatusApplyConfiguration> ResourceStatus() {
    return Ꮡ(new ResourceStatusApplyConfiguration());
}

internal static ж<ResourceStatusApplyConfiguration> WithName⁔(/*this*/ ж<ResourceStatusApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceStatusApplyConfiguration> WithResources⁔(/*this*/ ж<ResourceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceHealthApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResources");
        }
        b.Resources = append(b.Resources, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
