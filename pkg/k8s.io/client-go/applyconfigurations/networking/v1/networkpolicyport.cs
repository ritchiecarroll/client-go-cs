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

using corev1 = global::go.k8s.io.api.core.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct NetworkPolicyPortApplyConfiguration {
    public ж<corev1.Protocol> Protocol; /*`json:"protocol,omitempty"`*/
    public ж<intstr.IntOrString> Port; /*`json:"port,omitempty"`*/
    public ж<int32> EndPort; /*`json:"endPort,omitempty"`*/
}

public static ж<NetworkPolicyPortApplyConfiguration> NetworkPolicyPort() {
    return Ꮡ(new NetworkPolicyPortApplyConfiguration());
}

internal static ж<NetworkPolicyPortApplyConfiguration> WithProtocol⁔(/*this*/ ж<NetworkPolicyPortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Protocol = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NetworkPolicyPortApplyConfiguration> WithPort⁔(/*this*/ ж<NetworkPolicyPortApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Port = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NetworkPolicyPortApplyConfiguration> WithEndPort⁔(/*this*/ ж<NetworkPolicyPortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.EndPort = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
