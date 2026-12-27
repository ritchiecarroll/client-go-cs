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

partial class v1_package {

partial struct WeightedPodAffinityTermApplyConfiguration {
    public ж<int32> Weight; /*`json:"weight,omitempty"`*/
    public ж<PodAffinityTermApplyConfiguration> PodAffinityTerm; /*`json:"podAffinityTerm,omitempty"`*/
}

public static ж<WeightedPodAffinityTermApplyConfiguration> WeightedPodAffinityTerm() {
    return Ꮡ(new WeightedPodAffinityTermApplyConfiguration());
}

internal static ж<WeightedPodAffinityTermApplyConfiguration> WithWeight⁔(/*this*/ ж<WeightedPodAffinityTermApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Weight = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WeightedPodAffinityTermApplyConfiguration> WithPodAffinityTerm⁔(/*this*/ ж<WeightedPodAffinityTermApplyConfiguration> Ꮡb, ж<PodAffinityTermApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodAffinityTerm = value;
    return Ꮡb;
}

} // end v1_package
