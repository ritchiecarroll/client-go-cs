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

namespace go.k8s.io.client_go.applyconfigurations.certificates;

using certificatesv1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using ꓸꓸꓸbyte = variadic<byte>;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1beta1ꓸKeyUsage = variadic<global::go.k8s.io.api.certificates.v1beta1_package.KeyUsage>;

partial class v1beta1_package {

partial struct CertificateSigningRequestSpecApplyConfiguration {
    public slice<byte> Request; /*`json:"request,omitempty"`*/
    public ж<@string> SignerName; /*`json:"signerName,omitempty"`*/
    public ж<int32> ExpirationSeconds; /*`json:"expirationSeconds,omitempty"`*/
    public slice<certificatesv1beta1.KeyUsage> Usages; /*`json:"usages,omitempty"`*/
    public ж<@string> Username; /*`json:"username,omitempty"`*/
    public ж<@string> UID; /*`json:"uid,omitempty"`*/
    public slice<@string> Groups; /*`json:"groups,omitempty"`*/
    public map<@string, certificatesv1beta1.ExtraValue> Extra; /*`json:"extra,omitempty"`*/
}

public static ж<CertificateSigningRequestSpecApplyConfiguration> CertificateSigningRequestSpec() {
    return Ꮡ(new CertificateSigningRequestSpecApplyConfiguration());
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithRequest⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Request = append(b.Request, values[i]);
    }
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithSignerName⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SignerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithExpirationSeconds⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExpirationSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithUsages⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1beta1ꓸKeyUsage valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Usages = append(b.Usages, values[i]);
    }
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithUsername⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Username = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithUID⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithGroups⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Groups = append(b.Groups, values[i]);
    }
    return Ꮡb;
}

internal static ж<CertificateSigningRequestSpecApplyConfiguration> WithExtra⁔(/*this*/ ж<CertificateSigningRequestSpecApplyConfiguration> Ꮡb, map<@string, certificatesv1beta1.ExtraValue> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.Extra == nil && len(entries) > 0) {
        b.Extra = new map<@string, certificatesv1beta1.ExtraValue>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.Extra[k] = v;
    }
    return Ꮡb;
}

} // end v1beta1_package
