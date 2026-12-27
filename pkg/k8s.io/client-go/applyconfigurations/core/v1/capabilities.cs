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
using ꓸꓸꓸv1ꓸCapability = variadic<global::go.k8s.io.api.core.v1_package.Capability>;

partial class v1_package {

partial struct CapabilitiesApplyConfiguration {
    public slice<corev1.Capability> Add; /*`json:"add,omitempty"`*/
    public slice<corev1.Capability> Drop; /*`json:"drop,omitempty"`*/
}

public static ж<CapabilitiesApplyConfiguration> Capabilities() {
    return Ꮡ(new CapabilitiesApplyConfiguration());
}

internal static ж<CapabilitiesApplyConfiguration> WithAdd⁔(/*this*/ ж<CapabilitiesApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸCapability valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Add = append(b.Add, values[i]);
    }
    return Ꮡb;
}

internal static ж<CapabilitiesApplyConfiguration> WithDrop⁔(/*this*/ ж<CapabilitiesApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸCapability valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Drop = append(b.Drop, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
