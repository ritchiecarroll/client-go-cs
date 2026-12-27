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

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸLabelSelectorApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.LabelSelectorApplyConfiguration>>;

partial class v1_package {

partial struct AggregationRuleApplyConfiguration {
    public slice<metav1.LabelSelectorApplyConfiguration> ClusterRoleSelectors; /*`json:"clusterRoleSelectors,omitempty"`*/
}

public static ж<AggregationRuleApplyConfiguration> AggregationRule() {
    return Ꮡ(new AggregationRuleApplyConfiguration());
}

internal static ж<AggregationRuleApplyConfiguration> WithClusterRoleSelectors⁔(/*this*/ ж<AggregationRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸLabelSelectorApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithClusterRoleSelectors");
        }
        b.ClusterRoleSelectors = append(b.ClusterRoleSelectors, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
