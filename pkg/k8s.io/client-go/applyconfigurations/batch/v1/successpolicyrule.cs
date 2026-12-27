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

partial class v1_package {

partial struct SuccessPolicyRuleApplyConfiguration {
    public ж<@string> SucceededIndexes; /*`json:"succeededIndexes,omitempty"`*/
    public ж<int32> SucceededCount; /*`json:"succeededCount,omitempty"`*/
}

public static ж<SuccessPolicyRuleApplyConfiguration> SuccessPolicyRule() {
    return Ꮡ(new SuccessPolicyRuleApplyConfiguration());
}

internal static ж<SuccessPolicyRuleApplyConfiguration> WithSucceededIndexes⁔(/*this*/ ж<SuccessPolicyRuleApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SucceededIndexes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<SuccessPolicyRuleApplyConfiguration> WithSucceededCount⁔(/*this*/ ж<SuccessPolicyRuleApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SucceededCount = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
