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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct ContainerRestartRuleApplyConfiguration {
    public ж<corev1.ContainerRestartRuleAction> Action; /*`json:"action,omitempty"`*/
    public ж<ContainerRestartRuleOnExitCodesApplyConfiguration> ExitCodes; /*`json:"exitCodes,omitempty"`*/
}

public static ж<ContainerRestartRuleApplyConfiguration> ContainerRestartRule() {
    return Ꮡ(new ContainerRestartRuleApplyConfiguration());
}

internal static ж<ContainerRestartRuleApplyConfiguration> WithAction⁔(/*this*/ ж<ContainerRestartRuleApplyConfiguration> Ꮡb, corev1.ContainerRestartRuleAction valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Action = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerRestartRuleApplyConfiguration> WithExitCodes⁔(/*this*/ ж<ContainerRestartRuleApplyConfiguration> Ꮡb, ж<ContainerRestartRuleOnExitCodesApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ExitCodes = value;
    return Ꮡb;
}

} // end v1_package
