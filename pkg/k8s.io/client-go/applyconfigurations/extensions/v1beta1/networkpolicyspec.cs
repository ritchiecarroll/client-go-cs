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

namespace go.k8s.io.client_go.applyconfigurations.extensions;

using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using ꓸꓸꓸv1beta1ꓸPolicyType = variadic<global::go.k8s.io.api.extensions.v1beta1_package.PolicyType>;
using ꓸꓸꓸжNetworkPolicyEgressRuleApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyEgressRuleApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyIngressRuleApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyIngressRuleApplyConfiguration>>;

partial class v1beta1_package {

partial struct NetworkPolicySpecApplyConfiguration {
    public ж<v1.LabelSelectorApplyConfiguration> PodSelector; /*`json:"podSelector,omitempty"`*/
    public slice<NetworkPolicyIngressRuleApplyConfiguration> Ingress; /*`json:"ingress,omitempty"`*/
    public slice<NetworkPolicyEgressRuleApplyConfiguration> Egress; /*`json:"egress,omitempty"`*/
    public slice<extensionsv1beta1.PolicyType> PolicyTypes; /*`json:"policyTypes,omitempty"`*/
}

public static ж<NetworkPolicySpecApplyConfiguration> NetworkPolicySpec() {
    return Ꮡ(new NetworkPolicySpecApplyConfiguration());
}

internal static ж<NetworkPolicySpecApplyConfiguration> WithPodSelector⁔(/*this*/ ж<NetworkPolicySpecApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodSelector = value;
    return Ꮡb;
}

internal static ж<NetworkPolicySpecApplyConfiguration> WithIngress⁔(/*this*/ ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyIngressRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithIngress");
        }
        b.Ingress = append(b.Ingress, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NetworkPolicySpecApplyConfiguration> WithEgress⁔(/*this*/ ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyEgressRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithEgress");
        }
        b.Egress = append(b.Egress, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NetworkPolicySpecApplyConfiguration> WithPolicyTypes⁔(/*this*/ ж<NetworkPolicySpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸPolicyType valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.PolicyTypes = append(b.PolicyTypes, values[i]);
    }
    return Ꮡb;
}

} // end v1beta1_package
