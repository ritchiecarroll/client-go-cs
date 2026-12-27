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

using ꓸꓸꓸжNetworkPolicyPeerApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyPeerApplyConfiguration>>;
using ꓸꓸꓸжNetworkPolicyPortApplyConfiguration = variadic<ж<v1beta1_package.NetworkPolicyPortApplyConfiguration>>;

partial class v1beta1_package {

partial struct NetworkPolicyIngressRuleApplyConfiguration {
    public slice<NetworkPolicyPortApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
    public slice<NetworkPolicyPeerApplyConfiguration> From; /*`json:"from,omitempty"`*/
}

public static ж<NetworkPolicyIngressRuleApplyConfiguration> NetworkPolicyIngressRule() {
    return Ꮡ(new NetworkPolicyIngressRuleApplyConfiguration());
}

internal static ж<NetworkPolicyIngressRuleApplyConfiguration> WithPorts⁔(/*this*/ ж<NetworkPolicyIngressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPortApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.Ports = append(b.Ports, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<NetworkPolicyIngressRuleApplyConfiguration> WithFrom⁔(/*this*/ ж<NetworkPolicyIngressRuleApplyConfiguration> Ꮡb, params ꓸꓸꓸжNetworkPolicyPeerApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithFrom");
        }
        b.From = append(b.From, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta1_package
