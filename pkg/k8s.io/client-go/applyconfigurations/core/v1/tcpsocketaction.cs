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

using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;

partial class v1_package {

partial struct TCPSocketActionApplyConfiguration {
    public ж<intstr.IntOrString> Port; /*`json:"port,omitempty"`*/
    public ж<@string> Host; /*`json:"host,omitempty"`*/
}

public static ж<TCPSocketActionApplyConfiguration> TCPSocketAction() {
    return Ꮡ(new TCPSocketActionApplyConfiguration());
}

internal static ж<TCPSocketActionApplyConfiguration> WithPort⁔(/*this*/ ж<TCPSocketActionApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Port = Ꮡvalue;
    return Ꮡb;
}

internal static ж<TCPSocketActionApplyConfiguration> WithHost⁔(/*this*/ ж<TCPSocketActionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Host = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
