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

using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸжTaintApplyConfiguration = variadic<ж<v1_package.TaintApplyConfiguration>>;

partial class v1_package {

partial struct NodeSpecApplyConfiguration {
    public ж<@string> PodCIDR; /*`json:"podCIDR,omitempty"`*/
    public slice<@string> PodCIDRs; /*`json:"podCIDRs,omitempty"`*/
    public ж<@string> ProviderID; /*`json:"providerID,omitempty"`*/
    public ж<bool> Unschedulable; /*`json:"unschedulable,omitempty"`*/
    public slice<TaintApplyConfiguration> Taints; /*`json:"taints,omitempty"`*/
    public ж<NodeConfigSourceApplyConfiguration> ConfigSource; /*`json:"configSource,omitempty"`*/
    public ж<@string> DoNotUseExternalID; /*`json:"externalID,omitempty"`*/
    public ж<NodePodPreemptionPolicyApplyConfiguration> PodPreemptionPolicy; /*`json:"podPreemptionPolicy,omitempty"`*/
}

public static ж<NodeSpecApplyConfiguration> NodeSpec() {
    return Ꮡ(new NodeSpecApplyConfiguration());
}

internal static ж<NodeSpecApplyConfiguration> WithPodCIDR⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodCIDR = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithPodCIDRs⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.PodCIDRs = append(b.PodCIDRs, values[i]);
    }
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithProviderID⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ProviderID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithUnschedulable⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Unschedulable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithTaints⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжTaintApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTaints");
        }
        b.Taints = append(b.Taints, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithConfigSource⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, ж<NodeConfigSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ConfigSource = value;
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithDoNotUseExternalID⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DoNotUseExternalID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeSpecApplyConfiguration> WithPodPreemptionPolicy⁔(/*this*/ ж<NodeSpecApplyConfiguration> Ꮡb, ж<NodePodPreemptionPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodPreemptionPolicy = value;
    return Ꮡb;
}

} // end v1_package
