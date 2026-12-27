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
using ꓸꓸꓸжHTTPHeaderApplyConfiguration = variadic<ж<v1_package.HTTPHeaderApplyConfiguration>>;

partial class v1_package {

partial struct HTTPGetActionApplyConfiguration {
    public ж<@string> Path; /*`json:"path,omitempty"`*/
    public ж<intstr.IntOrString> Port; /*`json:"port,omitempty"`*/
    public ж<@string> Host; /*`json:"host,omitempty"`*/
    public ж<corev1.URIScheme> Scheme; /*`json:"scheme,omitempty"`*/
    public slice<HTTPHeaderApplyConfiguration> HTTPHeaders; /*`json:"httpHeaders,omitempty"`*/
    public ж<corev1.HTTPProtocol> Protocol; /*`json:"protocol,omitempty"`*/
}

public static ж<HTTPGetActionApplyConfiguration> HTTPGetAction() {
    return Ꮡ(new HTTPGetActionApplyConfiguration());
}

internal static ж<HTTPGetActionApplyConfiguration> WithPath⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Path = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPGetActionApplyConfiguration> WithPort⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, intstr.IntOrString valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Port = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPGetActionApplyConfiguration> WithHost⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Host = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPGetActionApplyConfiguration> WithScheme⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, corev1.URIScheme valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Scheme = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HTTPGetActionApplyConfiguration> WithHTTPHeaders⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, params ꓸꓸꓸжHTTPHeaderApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithHTTPHeaders");
        }
        b.HTTPHeaders = append(b.HTTPHeaders, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<HTTPGetActionApplyConfiguration> WithProtocol⁔(/*this*/ ж<HTTPGetActionApplyConfiguration> Ꮡb, corev1.HTTPProtocol valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Protocol = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
