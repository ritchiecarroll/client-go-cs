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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using admissionregistrationv1 = global::go.k8s.io.api.admissionregistration.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸOperationType = variadic<global::go.k8s.io.api.admissionregistration.v1_package.OperationType>;

partial class v1alpha1_package {

partial struct NamedRuleWithOperationsApplyConfiguration {
    public slice<@string> ResourceNames; /*`json:"resourceNames,omitempty"`*/
    /*embed*/ public global::go.k8s.io.client_go.applyconfigurations.admissionregistration.v1_package.RuleWithOperationsApplyConfiguration RuleWithOperationsApplyConfiguration; /*`json:""`*/
}

public static ж<NamedRuleWithOperationsApplyConfiguration> NamedRuleWithOperations() {
    return Ꮡ(new NamedRuleWithOperationsApplyConfiguration());
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithResourceNames⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ResourceNames = append(b.ResourceNames, values[i]);
    }
    return Ꮡb;
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithOperations⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸOperationType valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.RuleWithOperationsApplyConfiguration.Operations = append(b.RuleWithOperationsApplyConfiguration.Operations, values[i]);
    }
    return Ꮡb;
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithAPIGroups⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.RuleApplyConfiguration.APIGroups = append(b.RuleApplyConfiguration.APIGroups, values[i]);
    }
    return Ꮡb;
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithAPIVersions⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.RuleApplyConfiguration.APIVersions = append(b.RuleApplyConfiguration.APIVersions, values[i]);
    }
    return Ꮡb;
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithResources⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.RuleApplyConfiguration.Resources = append(b.RuleApplyConfiguration.Resources, values[i]);
    }
    return Ꮡb;
}

internal static ж<NamedRuleWithOperationsApplyConfiguration> WithScope⁔(/*this*/ ж<NamedRuleWithOperationsApplyConfiguration> Ꮡb, admissionregistrationv1.ScopeType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RuleApplyConfiguration.Scope = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
