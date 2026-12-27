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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial struct IngressTLSApplyConfiguration {
    public slice<@string> Hosts; /*`json:"hosts,omitempty"`*/
    public ж<@string> SecretName; /*`json:"secretName,omitempty"`*/
}

public static ж<IngressTLSApplyConfiguration> IngressTLS() {
    return Ꮡ(new IngressTLSApplyConfiguration());
}

internal static ж<IngressTLSApplyConfiguration> WithHosts⁔(/*this*/ ж<IngressTLSApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Hosts = append(b.Hosts, values[i]);
    }
    return Ꮡb;
}

internal static ж<IngressTLSApplyConfiguration> WithSecretName⁔(/*this*/ ж<IngressTLSApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SecretName = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
