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

using ꓸꓸꓸжNonResourcePolicyRuleApplyConfiguration = variadic<ж<v1beta2_package.NonResourcePolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжResourcePolicyRuleApplyConfiguration = variadic<ж<v1beta2_package.ResourcePolicyRuleApplyConfiguration>>;
using ꓸꓸꓸжSubjectApplyConfiguration = variadic<ж<v1beta2_package.SubjectApplyConfiguration>>;

partial class v1beta2_package {

partial struct PolicyRulesWithSubjectsApplyConfiguration {
    public slice<SubjectApplyConfiguration> Subjects; /*`json:"subjects,omitempty"`*/
    public slice<ResourcePolicyRuleApplyConfiguration> ResourceRules; /*`json:"resourceRules,omitempty"`*/
    public slice<NonResourcePolicyRuleApplyConfiguration> NonResourceRules; /*`json:"nonResourceRules,omitempty"`*/
}

public static ж<PolicyRulesWithSubjectsApplyConfiguration> PolicyRulesWithSubjects() {
    return Ꮡ(new PolicyRulesWithSubjectsApplyConfiguration());
}

internal static ж<PolicyRulesWithSubjectsApplyConfiguration> WithSubjects⁔(/*this*/ ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжSubjectApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSubjects");
        }
        b.Subjects = append(b.Subjects, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PolicyRulesWithSubjectsApplyConfiguration> WithResourceRules⁔(/*this*/ ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourcePolicyRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResourceRules");
        }
        b.ResourceRules = append(b.ResourceRules, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PolicyRulesWithSubjectsApplyConfiguration> WithNonResourceRules⁔(/*this*/ ж<PolicyRulesWithSubjectsApplyConfiguration> Ꮡb, params ꓸꓸꓸжNonResourcePolicyRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithNonResourceRules");
        }
        b.NonResourceRules = append(b.NonResourceRules, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta2_package
