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

using ꓸꓸꓸжIngressRuleApplyConfiguration = variadic<ж<v1_package.IngressRuleApplyConfiguration>>;
using ꓸꓸꓸжIngressTLSApplyConfiguration = variadic<ж<v1_package.IngressTLSApplyConfiguration>>;

partial class v1_package {

partial struct IngressSpecApplyConfiguration {
    public ж<@string> IngressClassName; /*`json:"ingressClassName,omitempty"`*/
    public ж<IngressBackendApplyConfiguration> DefaultBackend; /*`json:"defaultBackend,omitempty"`*/
    public slice<IngressTLSApplyConfiguration> TLS; /*`json:"tls,omitempty"`*/
    public slice<IngressRuleApplyConfiguration> Rules; /*`json:"rules,omitempty"`*/
}

public static ж<IngressSpecApplyConfiguration> IngressSpec() {
    return Ꮡ(new IngressSpecApplyConfiguration());
}

internal static ж<IngressSpecApplyConfiguration> WithIngressClassName⁔(/*this*/ ж<IngressSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IngressClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressSpecApplyConfiguration> WithDefaultBackend⁔(/*this*/ ж<IngressSpecApplyConfiguration> Ꮡb, ж<IngressBackendApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DefaultBackend = value;
    return Ꮡb;
}

internal static ж<IngressSpecApplyConfiguration> WithTLS⁔(/*this*/ ж<IngressSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressTLSApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTLS");
        }
        b.TLS = append(b.TLS, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<IngressSpecApplyConfiguration> WithRules⁔(/*this*/ ж<IngressSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressRuleApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRules");
        }
        b.Rules = append(b.Rules, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
