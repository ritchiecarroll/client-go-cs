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

using ꓸꓸꓸжPodAffinityTermApplyConfiguration = variadic<ж<v1_package.PodAffinityTermApplyConfiguration>>;
using ꓸꓸꓸжWeightedPodAffinityTermApplyConfiguration = variadic<ж<v1_package.WeightedPodAffinityTermApplyConfiguration>>;

partial class v1_package {

partial struct PodAntiAffinityApplyConfiguration {
    public slice<PodAffinityTermApplyConfiguration> RequiredDuringSchedulingIgnoredDuringExecution; /*`json:"requiredDuringSchedulingIgnoredDuringExecution,omitempty"`*/
    public slice<WeightedPodAffinityTermApplyConfiguration> PreferredDuringSchedulingIgnoredDuringExecution; /*`json:"preferredDuringSchedulingIgnoredDuringExecution,omitempty"`*/
}

public static ж<PodAntiAffinityApplyConfiguration> PodAntiAffinity() {
    return Ꮡ(new PodAntiAffinityApplyConfiguration());
}

internal static ж<PodAntiAffinityApplyConfiguration> WithRequiredDuringSchedulingIgnoredDuringExecution⁔(/*this*/ ж<PodAntiAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodAffinityTermApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRequiredDuringSchedulingIgnoredDuringExecution");
        }
        b.RequiredDuringSchedulingIgnoredDuringExecution = append(b.RequiredDuringSchedulingIgnoredDuringExecution, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodAntiAffinityApplyConfiguration> WithPreferredDuringSchedulingIgnoredDuringExecution⁔(/*this*/ ж<PodAntiAffinityApplyConfiguration> Ꮡb, params ꓸꓸꓸжWeightedPodAffinityTermApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPreferredDuringSchedulingIgnoredDuringExecution");
        }
        b.PreferredDuringSchedulingIgnoredDuringExecution = append(b.PreferredDuringSchedulingIgnoredDuringExecution, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
