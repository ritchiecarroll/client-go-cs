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
using v2 = global::go.k8s.io.api.autoscaling.v2_package;

partial class v2_package {

partial struct HPAScalingPolicyApplyConfiguration {
    public ж<autoscalingv2.HPAScalingPolicyType> Type; /*`json:"type,omitempty"`*/
    public ж<int32> Value; /*`json:"value,omitempty"`*/
    public ж<int32> PeriodSeconds; /*`json:"periodSeconds,omitempty"`*/
}

public static ж<HPAScalingPolicyApplyConfiguration> HPAScalingPolicy() {
    return Ꮡ(new HPAScalingPolicyApplyConfiguration());
}

internal static ж<HPAScalingPolicyApplyConfiguration> WithType⁔(/*this*/ ж<HPAScalingPolicyApplyConfiguration> Ꮡb, autoscalingv2.HPAScalingPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HPAScalingPolicyApplyConfiguration> WithValue⁔(/*this*/ ж<HPAScalingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HPAScalingPolicyApplyConfiguration> WithPeriodSeconds⁔(/*this*/ ж<HPAScalingPolicyApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PeriodSeconds = Ꮡvalue;
    return Ꮡb;
}

} // end v2_package
