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

partial class v1_package {

partial struct NodeAddressApplyConfiguration {
    public ж<corev1.NodeAddressType> Type; /*`json:"type,omitempty"`*/
    public ж<@string> Address; /*`json:"address,omitempty"`*/
}

public static ж<NodeAddressApplyConfiguration> NodeAddress() {
    return Ꮡ(new NodeAddressApplyConfiguration());
}

internal static ж<NodeAddressApplyConfiguration> WithType⁔(/*this*/ ж<NodeAddressApplyConfiguration> Ꮡb, corev1.NodeAddressType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NodeAddressApplyConfiguration> WithAddress⁔(/*this*/ ж<NodeAddressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Address = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
