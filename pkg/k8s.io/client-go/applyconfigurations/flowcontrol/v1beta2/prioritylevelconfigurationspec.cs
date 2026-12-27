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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;

partial class v1beta2_package {

partial struct PriorityLevelConfigurationSpecApplyConfiguration {
    public ж<flowcontrolv1beta2.PriorityLevelEnablement> Type; /*`json:"type,omitempty"`*/
    public ж<LimitedPriorityLevelConfigurationApplyConfiguration> Limited; /*`json:"limited,omitempty"`*/
    public ж<ExemptPriorityLevelConfigurationApplyConfiguration> Exempt; /*`json:"exempt,omitempty"`*/
}

public static ж<PriorityLevelConfigurationSpecApplyConfiguration> PriorityLevelConfigurationSpec() {
    return Ꮡ(new PriorityLevelConfigurationSpecApplyConfiguration());
}

internal static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithType⁔(/*this*/ ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, flowcontrolv1beta2.PriorityLevelEnablement valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithLimited⁔(/*this*/ ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, ж<LimitedPriorityLevelConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Limited = value;
    return Ꮡb;
}

internal static ж<PriorityLevelConfigurationSpecApplyConfiguration> WithExempt⁔(/*this*/ ж<PriorityLevelConfigurationSpecApplyConfiguration> Ꮡb, ж<ExemptPriorityLevelConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Exempt = value;
    return Ꮡb;
}

} // end v1beta2_package
