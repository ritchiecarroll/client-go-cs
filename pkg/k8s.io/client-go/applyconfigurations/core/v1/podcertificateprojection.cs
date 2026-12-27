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

partial class v1_package {

partial struct PodCertificateProjectionApplyConfiguration {
    public ж<@string> SignerName; /*`json:"signerName,omitempty"`*/
    public ж<@string> KeyType; /*`json:"keyType,omitempty"`*/
    public ж<int32> MaxExpirationSeconds; /*`json:"maxExpirationSeconds,omitempty"`*/
    public ж<@string> CredentialBundlePath; /*`json:"credentialBundlePath,omitempty"`*/
    public ж<@string> KeyPath; /*`json:"keyPath,omitempty"`*/
    public ж<@string> CertificateChainPath; /*`json:"certificateChainPath,omitempty"`*/
    public map<@string, @string> UserAnnotations; /*`json:"userAnnotations,omitempty"`*/
    public ж<int64> User; /*`json:"user,omitempty"`*/
}

public static ж<PodCertificateProjectionApplyConfiguration> PodCertificateProjection() {
    return Ꮡ(new PodCertificateProjectionApplyConfiguration());
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithSignerName⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SignerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithKeyType⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KeyType = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithMaxExpirationSeconds⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxExpirationSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithCredentialBundlePath⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CredentialBundlePath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithKeyPath⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.KeyPath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithCertificateChainPath⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CertificateChainPath = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithUserAnnotations⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, map<@string, @string> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.UserAnnotations == nil && len(entries) > 0) {
        b.UserAnnotations = new map<@string, @string>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.UserAnnotations[k] = v;
    }
    return Ꮡb;
}

internal static ж<PodCertificateProjectionApplyConfiguration> WithUser⁔(/*this*/ ж<PodCertificateProjectionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.User = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
