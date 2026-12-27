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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta3_package {

partial struct NonResourcePolicyRuleApplyConfiguration {
    public slice<@string> Verbs; /*`json:"verbs,omitempty"`*/
    public slice<@string> NonResourceURLs; /*`json:"nonResourceURLs,omitempty"`*/
}

public static ж<NonResourcePolicyRuleApplyConfiguration> NonResourcePolicyRule() {
    return Ꮡ(new NonResourcePolicyRuleApplyConfiguration());
}

internal static ж<NonResourcePolicyRuleApplyConfiguration> WithVerbs⁔(/*this*/ ж<NonResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Verbs = append(b.Verbs, values[i]);
    }
    return Ꮡb;
}

internal static ж<NonResourcePolicyRuleApplyConfiguration> WithNonResourceURLs⁔(/*this*/ ж<NonResourcePolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.NonResourceURLs = append(b.NonResourceURLs, values[i]);
    }
    return Ꮡb;
}

} // end v1beta3_package
