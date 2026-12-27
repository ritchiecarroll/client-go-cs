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

using admissionregistrationv1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1alpha1 = global::go.k8s.io.api.admissionregistration.v1alpha1_package;
using ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration = variadic<ж<v1alpha1_package.NamedRuleWithOperationsApplyConfiguration>>;

partial class v1alpha1_package {

partial struct MatchResourcesApplyConfiguration {
    public ж<v1.LabelSelectorApplyConfiguration> NamespaceSelector; /*`json:"namespaceSelector,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> ObjectSelector; /*`json:"objectSelector,omitempty"`*/
    public slice<NamedRuleWithOperationsApplyConfiguration> ResourceRules; /*`json:"resourceRules,omitempty"`*/
    public slice<NamedRuleWithOperationsApplyConfiguration> ExcludeResourceRules; /*`json:"excludeResourceRules,omitempty"`*/
    public ж<admissionregistrationv1alpha1.MatchPolicyType> MatchPolicy; /*`json:"matchPolicy,omitempty"`*/
}

public static ж<MatchResourcesApplyConfiguration> MatchResources() {
    return Ꮡ(new MatchResourcesApplyConfiguration());
}

internal static ж<MatchResourcesApplyConfiguration> WithNamespaceSelector⁔(/*this*/ ж<MatchResourcesApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NamespaceSelector = value;
    return Ꮡb;
}

internal static ж<MatchResourcesApplyConfiguration> WithObjectSelector⁔(/*this*/ ж<MatchResourcesApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ObjectSelector = value;
    return Ꮡb;
}

internal static ж<MatchResourcesApplyConfiguration> WithResourceRules⁔(/*this*/ ж<MatchResourcesApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration valuesʗp) {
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

internal static ж<MatchResourcesApplyConfiguration> WithExcludeResourceRules⁔(/*this*/ ж<MatchResourcesApplyConfiguration> Ꮡb, params ꓸꓸꓸжNamedRuleWithOperationsApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithExcludeResourceRules");
        }
        b.ExcludeResourceRules = append(b.ExcludeResourceRules, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<MatchResourcesApplyConfiguration> WithMatchPolicy⁔(/*this*/ ж<MatchResourcesApplyConfiguration> Ꮡb, admissionregistrationv1alpha1.MatchPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MatchPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
