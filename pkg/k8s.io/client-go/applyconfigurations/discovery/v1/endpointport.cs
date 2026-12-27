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

namespace go.k8s.io.client_go.applyconfigurations.discovery;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct EndpointPortApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<corev1.Protocol> Protocol; /*`json:"protocol,omitempty"`*/
    public ж<int32> Port; /*`json:"port,omitempty"`*/
    public ж<@string> AppProtocol; /*`json:"appProtocol,omitempty"`*/
}

public static ж<EndpointPortApplyConfiguration> EndpointPort() {
    return Ꮡ(new EndpointPortApplyConfiguration());
}

internal static ж<EndpointPortApplyConfiguration> WithName⁔(/*this*/ ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointPortApplyConfiguration> WithProtocol⁔(/*this*/ ж<EndpointPortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Protocol = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointPortApplyConfiguration> WithPort⁔(/*this*/ ж<EndpointPortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Port = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EndpointPortApplyConfiguration> WithAppProtocol⁔(/*this*/ ж<EndpointPortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AppProtocol = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
