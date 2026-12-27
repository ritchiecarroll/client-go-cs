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

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct PodAffinityTermApplyConfiguration {
    public ж<metav1.LabelSelectorApplyConfiguration> LabelSelector; /*`json:"labelSelector,omitempty"`*/
    public slice<@string> Namespaces; /*`json:"namespaces,omitempty"`*/
    public ж<@string> TopologyKey; /*`json:"topologyKey,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> NamespaceSelector; /*`json:"namespaceSelector,omitempty"`*/
    public slice<@string> MatchLabelKeys; /*`json:"matchLabelKeys,omitempty"`*/
    public slice<@string> MismatchLabelKeys; /*`json:"mismatchLabelKeys,omitempty"`*/
}

public static ж<PodAffinityTermApplyConfiguration> PodAffinityTerm() {
    return Ꮡ(new PodAffinityTermApplyConfiguration());
}

internal static ж<PodAffinityTermApplyConfiguration> WithLabelSelector⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LabelSelector = value;
    return Ꮡb;
}

internal static ж<PodAffinityTermApplyConfiguration> WithNamespaces⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Namespaces = append(b.Namespaces, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodAffinityTermApplyConfiguration> WithTopologyKey⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TopologyKey = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodAffinityTermApplyConfiguration> WithNamespaceSelector⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NamespaceSelector = value;
    return Ꮡb;
}

internal static ж<PodAffinityTermApplyConfiguration> WithMatchLabelKeys⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.MatchLabelKeys = append(b.MatchLabelKeys, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodAffinityTermApplyConfiguration> WithMismatchLabelKeys⁔(/*this*/ ж<PodAffinityTermApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.MismatchLabelKeys = append(b.MismatchLabelKeys, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
