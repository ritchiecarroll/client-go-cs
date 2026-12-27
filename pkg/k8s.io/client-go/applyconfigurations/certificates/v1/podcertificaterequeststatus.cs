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

using apismetav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1_package {

partial struct PodCertificateRequestStatusApplyConfiguration {
    public slice<metav1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<@string> CertificateChain; /*`json:"certificateChain,omitempty"`*/
    public ж<apismetav1.Time> NotBefore; /*`json:"notBefore,omitempty"`*/
    public ж<apismetav1.Time> BeginRefreshAt; /*`json:"beginRefreshAt,omitempty"`*/
    public ж<apismetav1.Time> NotAfter; /*`json:"notAfter,omitempty"`*/
}

public static ж<PodCertificateRequestStatusApplyConfiguration> PodCertificateRequestStatus() {
    return Ꮡ(new PodCertificateRequestStatusApplyConfiguration());
}

internal static ж<PodCertificateRequestStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PodCertificateRequestStatusApplyConfiguration> WithCertificateChain⁔(/*this*/ ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CertificateChain = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestStatusApplyConfiguration> WithNotBefore⁔(/*this*/ ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NotBefore = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestStatusApplyConfiguration> WithBeginRefreshAt⁔(/*this*/ ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BeginRefreshAt = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodCertificateRequestStatusApplyConfiguration> WithNotAfter⁔(/*this*/ ж<PodCertificateRequestStatusApplyConfiguration> Ꮡb, apismetav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NotAfter = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
