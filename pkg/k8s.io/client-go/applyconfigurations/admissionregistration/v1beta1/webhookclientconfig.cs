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

namespace go.k8s.io.client_go.applyconfigurations.admissionregistration;

using ꓸꓸꓸbyte = variadic<byte>;

partial class v1beta1_package {

partial struct WebhookClientConfigApplyConfiguration {
    public ж<@string> URL; /*`json:"url,omitempty"`*/
    public ж<ServiceReferenceApplyConfiguration> Service; /*`json:"service,omitempty"`*/
    public slice<byte> CABundle; /*`json:"caBundle,omitempty"`*/
}

public static ж<WebhookClientConfigApplyConfiguration> WebhookClientConfig() {
    return Ꮡ(new WebhookClientConfigApplyConfiguration());
}

internal static ж<WebhookClientConfigApplyConfiguration> WithURL⁔(/*this*/ ж<WebhookClientConfigApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.URL = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WebhookClientConfigApplyConfiguration> WithService⁔(/*this*/ ж<WebhookClientConfigApplyConfiguration> Ꮡb, ж<ServiceReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Service = value;
    return Ꮡb;
}

internal static ж<WebhookClientConfigApplyConfiguration> WithCABundle⁔(/*this*/ ж<WebhookClientConfigApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.CABundle = append(b.CABundle, values[i]);
    }
    return Ꮡb;
}

} // end v1beta1_package
