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

partial struct ContainerPortApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<int32> HostPort; /*`json:"hostPort,omitempty"`*/
    public ж<int32> ContainerPort; /*`json:"containerPort,omitempty"`*/
    public ж<corev1.Protocol> Protocol; /*`json:"protocol,omitempty"`*/
    public ж<@string> HostIP; /*`json:"hostIP,omitempty"`*/
}

public static ж<ContainerPortApplyConfiguration> ContainerPort() {
    return Ꮡ(new ContainerPortApplyConfiguration());
}

internal static ж<ContainerPortApplyConfiguration> WithName⁔(/*this*/ ж<ContainerPortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerPortApplyConfiguration> WithHostPort⁔(/*this*/ ж<ContainerPortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostPort = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerPortApplyConfiguration> WithContainerPort⁔(/*this*/ ж<ContainerPortApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerPort = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerPortApplyConfiguration> WithProtocol⁔(/*this*/ ж<ContainerPortApplyConfiguration> Ꮡb, corev1.Protocol valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Protocol = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerPortApplyConfiguration> WithHostIP⁔(/*this*/ ж<ContainerPortApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HostIP = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
