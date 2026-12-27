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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжPodGroupResourceClaimStatusApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupResourceClaimStatusApplyConfiguration>>;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1alpha3_package {

partial struct PodGroupStatusApplyConfiguration {
    public slice<v1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public slice<PodGroupResourceClaimStatusApplyConfiguration> ResourceClaimStatuses; /*`json:"resourceClaimStatuses,omitempty"`*/
}

public static ж<PodGroupStatusApplyConfiguration> PodGroupStatus() {
    return Ꮡ(new PodGroupStatusApplyConfiguration());
}

internal static ж<PodGroupStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<PodGroupStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodGroupStatusApplyConfiguration> WithResourceClaimStatuses⁔(/*this*/ ж<PodGroupStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResourceClaimStatuses");
        }
        b.ResourceClaimStatuses = append(b.ResourceClaimStatuses, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha3_package
