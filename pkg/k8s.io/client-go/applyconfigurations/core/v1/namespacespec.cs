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
using ꓸꓸꓸv1ꓸFinalizerName = variadic<global::go.k8s.io.api.core.v1_package.FinalizerName>;

partial class v1_package {

partial struct NamespaceSpecApplyConfiguration {
    public slice<corev1.FinalizerName> Finalizers; /*`json:"finalizers,omitempty"`*/
}

public static ж<NamespaceSpecApplyConfiguration> NamespaceSpec() {
    return Ꮡ(new NamespaceSpecApplyConfiguration());
}

internal static ж<NamespaceSpecApplyConfiguration> WithFinalizers⁔(/*this*/ ж<NamespaceSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸFinalizerName valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Finalizers = append(b.Finalizers, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
