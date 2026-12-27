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

partial struct PreferredSchedulingTermApplyConfiguration {
    public ж<int32> Weight; /*`json:"weight,omitempty"`*/
    public ж<NodeSelectorTermApplyConfiguration> Preference; /*`json:"preference,omitempty"`*/
}

public static ж<PreferredSchedulingTermApplyConfiguration> PreferredSchedulingTerm() {
    return Ꮡ(new PreferredSchedulingTermApplyConfiguration());
}

internal static ж<PreferredSchedulingTermApplyConfiguration> WithWeight⁔(/*this*/ ж<PreferredSchedulingTermApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Weight = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PreferredSchedulingTermApplyConfiguration> WithPreference⁔(/*this*/ ж<PreferredSchedulingTermApplyConfiguration> Ꮡb, ж<NodeSelectorTermApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Preference = value;
    return Ꮡb;
}

} // end v1_package
