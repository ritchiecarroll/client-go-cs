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
using ꓸꓸꓸv1ꓸResourceQuotaScope = variadic<global::go.k8s.io.api.core.v1_package.ResourceQuotaScope>;

partial class v1_package {

partial struct ResourceQuotaSpecApplyConfiguration {
    public ж<corev1.ResourceList> Hard; /*`json:"hard,omitempty"`*/
    public slice<corev1.ResourceQuotaScope> Scopes; /*`json:"scopes,omitempty"`*/
    public ж<ScopeSelectorApplyConfiguration> ScopeSelector; /*`json:"scopeSelector,omitempty"`*/
}

public static ж<ResourceQuotaSpecApplyConfiguration> ResourceQuotaSpec() {
    return Ꮡ(new ResourceQuotaSpecApplyConfiguration());
}

internal static ж<ResourceQuotaSpecApplyConfiguration> WithHard⁔(/*this*/ ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hard = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceQuotaSpecApplyConfiguration> WithScopes⁔(/*this*/ ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸResourceQuotaScope valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Scopes = append(b.Scopes, values[i]);
    }
    return Ꮡb;
}

internal static ж<ResourceQuotaSpecApplyConfiguration> WithScopeSelector⁔(/*this*/ ж<ResourceQuotaSpecApplyConfiguration> Ꮡb, ж<ScopeSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ScopeSelector = value;
    return Ꮡb;
}

} // end v1_package
