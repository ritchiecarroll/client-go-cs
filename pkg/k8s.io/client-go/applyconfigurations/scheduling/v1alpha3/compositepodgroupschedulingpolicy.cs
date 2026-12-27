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

using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;

partial class v1alpha3_package {

partial struct CompositePodGroupSchedulingPolicyApplyConfiguration {
    public ж<schedulingv1alpha3.CompositeBasicSchedulingPolicy> Basic; /*`json:"basic,omitempty"`*/
    public ж<CompositeGangSchedulingPolicyApplyConfiguration> Gang; /*`json:"gang,omitempty"`*/
}

public static ж<CompositePodGroupSchedulingPolicyApplyConfiguration> CompositePodGroupSchedulingPolicy() {
    return Ꮡ(new CompositePodGroupSchedulingPolicyApplyConfiguration());
}

internal static ж<CompositePodGroupSchedulingPolicyApplyConfiguration> WithBasic⁔(/*this*/ ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡb, schedulingv1alpha3.CompositeBasicSchedulingPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Basic = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupSchedulingPolicyApplyConfiguration> WithGang⁔(/*this*/ ж<CompositePodGroupSchedulingPolicyApplyConfiguration> Ꮡb, ж<CompositeGangSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Gang = value;
    return Ꮡb;
}

} // end v1alpha3_package
