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

namespace go.k8s.io.client_go.applyconfigurations.rbac;

using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial struct PolicyRuleApplyConfiguration {
    public slice<@string> Verbs; /*`json:"verbs,omitempty"`*/
    public slice<@string> APIGroups; /*`json:"apiGroups,omitempty"`*/
    public slice<@string> Resources; /*`json:"resources,omitempty"`*/
    public slice<@string> ResourceNames; /*`json:"resourceNames,omitempty"`*/
    public slice<@string> NonResourceURLs; /*`json:"nonResourceURLs,omitempty"`*/
}

public static ж<PolicyRuleApplyConfiguration> PolicyRule() {
    return Ꮡ(new PolicyRuleApplyConfiguration());
}

internal static ж<PolicyRuleApplyConfiguration> WithVerbs⁔(/*this*/ ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Verbs = append(b.Verbs, values[i]);
    }
    return Ꮡb;
}

internal static ж<PolicyRuleApplyConfiguration> WithAPIGroups⁔(/*this*/ ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.APIGroups = append(b.APIGroups, values[i]);
    }
    return Ꮡb;
}

internal static ж<PolicyRuleApplyConfiguration> WithResources⁔(/*this*/ ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Resources = append(b.Resources, values[i]);
    }
    return Ꮡb;
}

internal static ж<PolicyRuleApplyConfiguration> WithResourceNames⁔(/*this*/ ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ResourceNames = append(b.ResourceNames, values[i]);
    }
    return Ꮡb;
}

internal static ж<PolicyRuleApplyConfiguration> WithNonResourceURLs⁔(/*this*/ ж<PolicyRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.NonResourceURLs = append(b.NonResourceURLs, values[i]);
    }
    return Ꮡb;
}

} // end v1alpha1_package
