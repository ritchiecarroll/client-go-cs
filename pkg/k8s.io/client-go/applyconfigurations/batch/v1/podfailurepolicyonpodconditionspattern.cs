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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct PodFailurePolicyOnPodConditionsPatternApplyConfiguration {
    public ж<corev1.PodConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<corev1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
}

public static ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> PodFailurePolicyOnPodConditionsPattern() {
    return Ꮡ(new PodFailurePolicyOnPodConditionsPatternApplyConfiguration());
}

internal static ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> WithType⁔(/*this*/ ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> Ꮡb, corev1.PodConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> WithStatus⁔(/*this*/ ж<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
