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
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct ServicePortApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<corev1.Protocol> Protocol; /*`json:"protocol,omitempty"`*/
    public ж<@string> AppProtocol; /*`json:"appProtocol,omitempty"`*/
    public ж<int32> Port; /*`json:"port,omitempty"`*/
    public ж<intstr.IntOrString> TargetPort; /*`json:"targetPort,omitempty"`*/
    public ж<int32> NodePort; /*`json:"nodePort,omitempty"`*/
}

public static ж<ServicePortApplyConfiguration> ServicePort() {
    return Ꮡ(new ServicePortApplyConfiguration());
}

internal static ж<ServicePortApplyConfiguration> WithName⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServicePortApplyConfiguration> WithProtocol⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Protocol = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServicePortApplyConfiguration> WithAppProtocol⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AppProtocol = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServicePortApplyConfiguration> WithPort⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Port = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServicePortApplyConfiguration> WithTargetPort⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TargetPort = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ServicePortApplyConfiguration> WithNodePort⁔(/*this*/ ж<ServicePortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodePort = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
