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
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct TopologySpreadConstraintApplyConfiguration {
    public ж<int32> MaxSkew; /*`json:"maxSkew,omitempty"`*/
    public ж<@string> TopologyKey; /*`json:"topologyKey,omitempty"`*/
    public ж<corev1.UnsatisfiableConstraintAction> WhenUnsatisfiable; /*`json:"whenUnsatisfiable,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> LabelSelector; /*`json:"labelSelector,omitempty"`*/
    public ж<int32> MinDomains; /*`json:"minDomains,omitempty"`*/
    public ж<corev1.NodeInclusionPolicy> NodeAffinityPolicy; /*`json:"nodeAffinityPolicy,omitempty"`*/
    public ж<corev1.NodeInclusionPolicy> NodeTaintsPolicy; /*`json:"nodeTaintsPolicy,omitempty"`*/
    public slice<@string> MatchLabelKeys; /*`json:"matchLabelKeys,omitempty"`*/
}

public static ж<TopologySpreadConstraintApplyConfiguration> TopologySpreadConstraint() {
    return Ꮡ(new TopologySpreadConstraintApplyConfiguration());
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithMaxSkew⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxSkew = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithTopologyKey⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TopologyKey = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithWhenUnsatisfiable⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.UnsatisfiableConstraintAction valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.WhenUnsatisfiable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithLabelSelector⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LabelSelector = value;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithMinDomains⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinDomains = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithNodeAffinityPolicy⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.NodeInclusionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeAffinityPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithNodeTaintsPolicy⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, corev1.NodeInclusionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeTaintsPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TopologySpreadConstraintApplyConfiguration> WithMatchLabelKeys⁔(/*this*/ ж<TopologySpreadConstraintApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.MatchLabelKeys = append(b.MatchLabelKeys, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
