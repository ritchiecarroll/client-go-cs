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
using ꓸꓸꓸжResourceClaimApplyConfiguration = variadic<ж<v1_package.ResourceClaimApplyConfiguration>>;

partial class v1_package {

partial struct ResourceRequirementsApplyConfiguration {
    public ж<corev1.ResourceList> Limits; /*`json:"limits,omitempty"`*/
    public ж<corev1.ResourceList> Requests; /*`json:"requests,omitempty"`*/
    public slice<ResourceClaimApplyConfiguration> Claims; /*`json:"claims,omitempty"`*/
}

public static ж<ResourceRequirementsApplyConfiguration> ResourceRequirements() {
    return Ꮡ(new ResourceRequirementsApplyConfiguration());
}

internal static ж<ResourceRequirementsApplyConfiguration> WithLimits⁔(/*this*/ ж<ResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Limits = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceRequirementsApplyConfiguration> WithRequests⁔(/*this*/ ж<ResourceRequirementsApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Requests = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceRequirementsApplyConfiguration> WithClaims⁔(/*this*/ ж<ResourceRequirementsApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceClaimApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithClaims");
        }
        b.Claims = append(b.Claims, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
