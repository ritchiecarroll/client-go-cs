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
using v1 = global::go.k8s.io.api.admissionregistration.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct RuleApplyConfiguration {
    public slice<@string> APIGroups; /*`json:"apiGroups,omitempty"`*/
    public slice<@string> APIVersions; /*`json:"apiVersions,omitempty"`*/
    public slice<@string> Resources; /*`json:"resources,omitempty"`*/
    public ж<admissionregistrationv1.ScopeType> Scope; /*`json:"scope,omitempty"`*/
}

public static ж<RuleApplyConfiguration> Rule() {
    return Ꮡ(new RuleApplyConfiguration());
}

internal static ж<RuleApplyConfiguration> WithAPIGroups⁔(/*this*/ ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.APIGroups = append(b.APIGroups, values[i]);
    }
    return Ꮡb;
}

internal static ж<RuleApplyConfiguration> WithAPIVersions⁔(/*this*/ ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.APIVersions = append(b.APIVersions, values[i]);
    }
    return Ꮡb;
}

internal static ж<RuleApplyConfiguration> WithResources⁔(/*this*/ ж<RuleApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Resources = append(b.Resources, values[i]);
    }
    return Ꮡb;
}

internal static ж<RuleApplyConfiguration> WithScope⁔(/*this*/ ж<RuleApplyConfiguration> Ꮡb, admissionregistrationv1.ScopeType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Scope = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
