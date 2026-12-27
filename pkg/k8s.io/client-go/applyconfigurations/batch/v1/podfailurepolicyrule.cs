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

using batchv1 = global::go.k8s.io.api.batch.v1_package;
using v1 = global::go.k8s.io.api.batch.v1_package;
using ꓸꓸꓸжPodFailurePolicyOnPodConditionsPatternApplyConfiguration = variadic<ж<v1_package.PodFailurePolicyOnPodConditionsPatternApplyConfiguration>>;

partial class v1_package {

partial struct PodFailurePolicyRuleApplyConfiguration {
    public ж<batchv1.PodFailurePolicyAction> Action; /*`json:"action,omitempty"`*/
    public ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> OnExitCodes; /*`json:"onExitCodes,omitempty"`*/
    public slice<PodFailurePolicyOnPodConditionsPatternApplyConfiguration> OnPodConditions; /*`json:"onPodConditions,omitempty"`*/
}

public static ж<PodFailurePolicyRuleApplyConfiguration> PodFailurePolicyRule() {
    return Ꮡ(new PodFailurePolicyRuleApplyConfiguration());
}

internal static ж<PodFailurePolicyRuleApplyConfiguration> WithAction⁔(/*this*/ ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, batchv1.PodFailurePolicyAction valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Action = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodFailurePolicyRuleApplyConfiguration> WithOnExitCodes⁔(/*this*/ ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, ж<PodFailurePolicyOnExitCodesRequirementApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.OnExitCodes = value;
    return Ꮡb;
}

internal static ж<PodFailurePolicyRuleApplyConfiguration> WithOnPodConditions⁔(/*this*/ ж<PodFailurePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodFailurePolicyOnPodConditionsPatternApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithOnPodConditions");
        }
        b.OnPodConditions = append(b.OnPodConditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
