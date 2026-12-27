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
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct NodeSelectorRequirementApplyConfiguration {
    public ж<@string> Key; /*`json:"key,omitempty"`*/
    public ж<corev1.NodeSelectorOperator> Operator; /*`json:"operator,omitempty"`*/
    public slice<@string> Values; /*`json:"values,omitempty"`*/
}

public static ж<NodeSelectorRequirementApplyConfiguration> NodeSelectorRequirement() {
    return Ꮡ(new NodeSelectorRequirementApplyConfiguration());
}

internal static ж<NodeSelectorRequirementApplyConfiguration> WithKey⁔(/*this*/ ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Key = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSelectorRequirementApplyConfiguration> WithOperator⁔(/*this*/ ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, corev1.NodeSelectorOperator valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Operator = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSelectorRequirementApplyConfiguration> WithValues⁔(/*this*/ ж<NodeSelectorRequirementApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Values = append(b.Values, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
