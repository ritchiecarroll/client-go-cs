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

namespace go.k8s.io.client_go.applyconfigurations.policy;

using policyv1beta1 = global::go.k8s.io.api.policy.v1beta1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.policy.v1beta1_package;

partial class v1beta1_package {

partial struct PodDisruptionBudgetSpecApplyConfiguration {
    public ж<intstr.IntOrString> MinAvailable; /*`json:"minAvailable,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty"`*/
    public ж<policyv1beta1.UnhealthyPodEvictionPolicyType> UnhealthyPodEvictionPolicy; /*`json:"unhealthyPodEvictionPolicy,omitempty"`*/
}

public static ж<PodDisruptionBudgetSpecApplyConfiguration> PodDisruptionBudgetSpec() {
    return Ꮡ(new PodDisruptionBudgetSpecApplyConfiguration());
}

internal static ж<PodDisruptionBudgetSpecApplyConfiguration> WithMinAvailable⁔(/*this*/ ж<PodDisruptionBudgetSpecApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinAvailable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<PodDisruptionBudgetSpecApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetSpecApplyConfiguration> WithMaxUnavailable⁔(/*this*/ ж<PodDisruptionBudgetSpecApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxUnavailable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetSpecApplyConfiguration> WithUnhealthyPodEvictionPolicy⁔(/*this*/ ж<PodDisruptionBudgetSpecApplyConfiguration> Ꮡb, policyv1beta1.UnhealthyPodEvictionPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UnhealthyPodEvictionPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
