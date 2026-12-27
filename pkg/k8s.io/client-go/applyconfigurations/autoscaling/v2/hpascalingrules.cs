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

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;
using ꓸꓸꓸжHPAScalingPolicyApplyConfiguration = variadic<ж<v2_package.HPAScalingPolicyApplyConfiguration>>;

partial class v2_package {

partial struct HPAScalingRulesApplyConfiguration {
    public ж<int32> StabilizationWindowSeconds; /*`json:"stabilizationWindowSeconds,omitempty"`*/
    public ж<autoscalingv2.ScalingPolicySelect> SelectPolicy; /*`json:"selectPolicy,omitempty"`*/
    public slice<HPAScalingPolicyApplyConfiguration> Policies; /*`json:"policies,omitempty"`*/
    public ж<resource.Quantity> Tolerance; /*`json:"tolerance,omitempty"`*/
}

public static ж<HPAScalingRulesApplyConfiguration> HPAScalingRules() {
    return Ꮡ(new HPAScalingRulesApplyConfiguration());
}

internal static ж<HPAScalingRulesApplyConfiguration> WithStabilizationWindowSeconds⁔(/*this*/ ж<HPAScalingRulesApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StabilizationWindowSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HPAScalingRulesApplyConfiguration> WithSelectPolicy⁔(/*this*/ ж<HPAScalingRulesApplyConfiguration> Ꮡb, autoscalingv2.ScalingPolicySelect valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SelectPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HPAScalingRulesApplyConfiguration> WithPolicies⁔(/*this*/ ж<HPAScalingRulesApplyConfiguration> Ꮡb, params ꓸꓸꓸжHPAScalingPolicyApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPolicies");
        }
        b.Policies = append(b.Policies, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<HPAScalingRulesApplyConfiguration> WithTolerance⁔(/*this*/ ж<HPAScalingRulesApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Tolerance = Ꮡvalue;
    return Ꮡb;
}

} // end v2_package
