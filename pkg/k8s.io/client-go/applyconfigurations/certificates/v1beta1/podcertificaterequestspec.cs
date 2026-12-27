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

using types = global::go.k8s.io.apimachinery.pkg.types_package;
using ꓸꓸꓸbyte = variadic<byte>;

partial class v1beta1_package {

partial struct PodCertificateRequestSpecApplyConfiguration {
    public ж<@string> SignerName; /*`json:"signerName,omitempty"`*/
    public ж<@string> PodName; /*`json:"podName,omitempty"`*/
    public ж<types.UID> PodUID; /*`json:"podUID,omitempty"`*/
    public ж<@string> ServiceAccountName; /*`json:"serviceAccountName,omitempty"`*/
    public ж<types.UID> ServiceAccountUID; /*`json:"serviceAccountUID,omitempty"`*/
    public ж<types.NodeName> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<types.UID> NodeUID; /*`json:"nodeUID,omitempty"`*/
    public ж<int32> MaxExpirationSeconds; /*`json:"maxExpirationSeconds,omitempty"`*/
    public slice<byte> PKIXPublicKey; /*`json:"pkixPublicKey,omitempty"`*/
    public slice<byte> ProofOfPossession; /*`json:"proofOfPossession,omitempty"`*/
    public slice<byte> StubPKCS10Request; /*`json:"stubPKCS10Request,omitempty"`*/
    public map<@string, @string> UnverifiedUserAnnotations; /*`json:"unverifiedUserAnnotations,omitempty"`*/
}

public static ж<PodCertificateRequestSpecApplyConfiguration> PodCertificateRequestSpec() {
    return Ꮡ(new PodCertificateRequestSpecApplyConfiguration());
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithSignerName⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SignerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithPodName⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithPodUID⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodUID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithServiceAccountName⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceAccountName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithServiceAccountUID⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ServiceAccountUID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithNodeName⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.NodeName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithNodeUID⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeUID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithMaxExpirationSeconds⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxExpirationSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithPKIXPublicKey⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.PKIXPublicKey = append(b.PKIXPublicKey, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithProofOfPossession⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ProofOfPossession = append(b.ProofOfPossession, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithStubPKCS10Request⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸbyte valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.StubPKCS10Request = append(b.StubPKCS10Request, values[i]);
    }
    return Ꮡb;
}

internal static ж<PodCertificateRequestSpecApplyConfiguration> WithUnverifiedUserAnnotations⁔(/*this*/ ж<PodCertificateRequestSpecApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.UnverifiedUserAnnotations == nil && len(entries) > 0) {
        b.UnverifiedUserAnnotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.UnverifiedUserAnnotations[k] = v;
    }
    return Ꮡb;
}

} // end v1beta1_package
