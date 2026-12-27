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

using ꓸꓸꓸжTopologySelectorLabelRequirementApplyConfiguration = variadic<ж<v1_package.TopologySelectorLabelRequirementApplyConfiguration>>;

partial class v1_package {

partial struct TopologySelectorTermApplyConfiguration {
    public slice<TopologySelectorLabelRequirementApplyConfiguration> MatchLabelExpressions; /*`json:"matchLabelExpressions,omitempty"`*/
}

public static ж<TopologySelectorTermApplyConfiguration> TopologySelectorTerm() {
    return Ꮡ(new TopologySelectorTermApplyConfiguration());
}

internal static ж<TopologySelectorTermApplyConfiguration> WithMatchLabelExpressions⁔(/*this*/ ж<TopologySelectorTermApplyConfiguration> Ꮡb, params ꓸꓸꓸжTopologySelectorLabelRequirementApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMatchLabelExpressions");
        }
        b.MatchLabelExpressions = append(b.MatchLabelExpressions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
