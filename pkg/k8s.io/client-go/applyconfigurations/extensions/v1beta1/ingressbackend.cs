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

using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;

partial class v1beta1_package {

partial struct IngressBackendApplyConfiguration {
    public ж<@string> ServiceName; /*`json:"serviceName,omitempty"`*/
    public ж<intstr.IntOrString> ServicePort; /*`json:"servicePort,omitempty"`*/
    public ж<v1.TypedLocalObjectReferenceApplyConfiguration> Resource; /*`json:"resource,omitempty"`*/
}

public static ж<IngressBackendApplyConfiguration> IngressBackend() {
    return Ꮡ(new IngressBackendApplyConfiguration());
}

internal static ж<IngressBackendApplyConfiguration> WithServiceName⁔(/*this*/ ж<IngressBackendApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressBackendApplyConfiguration> WithServicePort⁔(/*this*/ ж<IngressBackendApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServicePort = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressBackendApplyConfiguration> WithResource⁔(/*this*/ ж<IngressBackendApplyConfiguration> Ꮡb, ж<v1.TypedLocalObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resource = value;
    return Ꮡb;
}

} // end v1beta1_package
