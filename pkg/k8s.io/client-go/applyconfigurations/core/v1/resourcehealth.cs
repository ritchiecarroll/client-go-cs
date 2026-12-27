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

partial class v1_package {

partial struct ResourceHealthApplyConfiguration {
    public ж<corev1.ResourceID> ResourceID; /*`json:"resourceID,omitempty"`*/
    public ж<corev1.ResourceHealthStatus> Health; /*`json:"health,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<ResourceHealthApplyConfiguration> ResourceHealth() {
    return Ꮡ(new ResourceHealthApplyConfiguration());
}

internal static ж<ResourceHealthApplyConfiguration> WithResourceID⁔(/*this*/ ж<ResourceHealthApplyConfiguration> Ꮡb, corev1.ResourceID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceHealthApplyConfiguration> WithHealth⁔(/*this*/ ж<ResourceHealthApplyConfiguration> Ꮡb, corev1.ResourceHealthStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Health = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceHealthApplyConfiguration> WithMessage⁔(/*this*/ ж<ResourceHealthApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
