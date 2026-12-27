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

namespace go.k8s.io.client_go.applyconfigurations.networking;

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1_package {

partial struct NetworkPolicyPeerApplyConfiguration {
    public ж<metav1.LabelSelectorApplyConfiguration> PodSelector; /*`json:"podSelector,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> NamespaceSelector; /*`json:"namespaceSelector,omitempty"`*/
    public ж<IPBlockApplyConfiguration> IPBlock; /*`json:"ipBlock,omitempty"`*/
}

public static ж<NetworkPolicyPeerApplyConfiguration> NetworkPolicyPeer() {
    return Ꮡ(new NetworkPolicyPeerApplyConfiguration());
}

internal static ж<NetworkPolicyPeerApplyConfiguration> WithPodSelector⁔(/*this*/ ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodSelector = value;
    return Ꮡb;
}

internal static ж<NetworkPolicyPeerApplyConfiguration> WithNamespaceSelector⁔(/*this*/ ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NamespaceSelector = value;
    return Ꮡb;
}

internal static ж<NetworkPolicyPeerApplyConfiguration> WithIPBlock⁔(/*this*/ ж<NetworkPolicyPeerApplyConfiguration> Ꮡb, ж<IPBlockApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.IPBlock = value;
    return Ꮡb;
}

} // end v1_package
