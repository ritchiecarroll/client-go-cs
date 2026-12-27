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

using ꓸꓸꓸжScopedResourceSelectorRequirementApplyConfiguration = variadic<ж<v1_package.ScopedResourceSelectorRequirementApplyConfiguration>>;

partial class v1_package {

partial struct ScopeSelectorApplyConfiguration {
    public slice<ScopedResourceSelectorRequirementApplyConfiguration> MatchExpressions; /*`json:"matchExpressions,omitempty"`*/
}

public static ж<ScopeSelectorApplyConfiguration> ScopeSelector() {
    return Ꮡ(new ScopeSelectorApplyConfiguration());
}

internal static ж<ScopeSelectorApplyConfiguration> WithMatchExpressions⁔(/*this*/ ж<ScopeSelectorApplyConfiguration> Ꮡb, params ꓸꓸꓸжScopedResourceSelectorRequirementApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMatchExpressions");
        }
        b.MatchExpressions = append(b.MatchExpressions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
