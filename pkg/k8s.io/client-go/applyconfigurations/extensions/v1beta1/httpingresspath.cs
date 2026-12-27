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
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial struct HTTPIngressPathApplyConfiguration {
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<extensionsv1beta1.PathType> PathType; /*`json:"pathType,omitempty"`*/
    public ж<IngressBackendApplyConfiguration> Backend; /*`json:"backend,omitempty"`*/
}

public static ж<HTTPIngressPathApplyConfiguration> HTTPIngressPath() {
    return Ꮡ(new HTTPIngressPathApplyConfiguration());
}

internal static ж<HTTPIngressPathApplyConfiguration> WithPath⁔(/*this*/ ж<HTTPIngressPathApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPIngressPathApplyConfiguration> WithPathType⁔(/*this*/ ж<HTTPIngressPathApplyConfiguration> Ꮡb, extensionsv1beta1.PathType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PathType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPIngressPathApplyConfiguration> WithBackend⁔(/*this*/ ж<HTTPIngressPathApplyConfiguration> Ꮡb, ж<IngressBackendApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Backend = value;
    return Ꮡb;
}

} // end v1beta1_package
