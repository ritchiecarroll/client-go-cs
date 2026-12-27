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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸжVolumeHealthConditionApplyConfiguration = variadic<ж<v1_package.VolumeHealthConditionApplyConfiguration>>;

partial class v1_package {

partial struct PodVolumeHealthApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public slice<VolumeHealthConditionApplyConfiguration> HealthConditions; /*`json:"healthConditions,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
}

public static ж<PodVolumeHealthApplyConfiguration> PodVolumeHealth() {
    return Ꮡ(new PodVolumeHealthApplyConfiguration());
}

internal static ж<PodVolumeHealthApplyConfiguration> WithName⁔(/*this*/ ж<PodVolumeHealthApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodVolumeHealthApplyConfiguration> WithHealthConditions⁔(/*this*/ ж<PodVolumeHealthApplyConfiguration> Ꮡb, params ꓸꓸꓸжVolumeHealthConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithHealthConditions");
        }
        b.HealthConditions = append(b.HealthConditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodVolumeHealthApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<PodVolumeHealthApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
