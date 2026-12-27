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

using ꓸꓸꓸжPolicyRulesWithSubjectsApplyConfiguration = variadic<ж<v1beta3_package.PolicyRulesWithSubjectsApplyConfiguration>>;

partial class v1beta3_package {

partial struct FlowSchemaSpecApplyConfiguration {
    public ж<PriorityLevelConfigurationReferenceApplyConfiguration> PriorityLevelConfiguration; /*`json:"priorityLevelConfiguration,omitempty"`*/
    public ж<int32> MatchingPrecedence; /*`json:"matchingPrecedence,omitempty"`*/
    public ж<FlowDistinguisherMethodApplyConfiguration> DistinguisherMethod; /*`json:"distinguisherMethod,omitempty"`*/
    public slice<PolicyRulesWithSubjectsApplyConfiguration> Rules; /*`json:"rules,omitempty"`*/
}

public static ж<FlowSchemaSpecApplyConfiguration> FlowSchemaSpec() {
    return Ꮡ(new FlowSchemaSpecApplyConfiguration());
}

internal static ж<FlowSchemaSpecApplyConfiguration> WithPriorityLevelConfiguration⁔(/*this*/ ж<FlowSchemaSpecApplyConfiguration> Ꮡb, ж<PriorityLevelConfigurationReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PriorityLevelConfiguration = value;
    return Ꮡb;
}

internal static ж<FlowSchemaSpecApplyConfiguration> WithMatchingPrecedence⁔(/*this*/ ж<FlowSchemaSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MatchingPrecedence = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlowSchemaSpecApplyConfiguration> WithDistinguisherMethod⁔(/*this*/ ж<FlowSchemaSpecApplyConfiguration> Ꮡb, ж<FlowDistinguisherMethodApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DistinguisherMethod = value;
    return Ꮡb;
}

internal static ж<FlowSchemaSpecApplyConfiguration> WithRules⁔(/*this*/ ж<FlowSchemaSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPolicyRulesWithSubjectsApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRules");
        }
        b.Rules = append(b.Rules, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta3_package
