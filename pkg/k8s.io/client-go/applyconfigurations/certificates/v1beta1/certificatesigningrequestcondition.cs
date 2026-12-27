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
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;

partial class v1beta1_package {

partial struct CertificateSigningRequestConditionApplyConfiguration {
    public ж<certificatesv1beta1.RequestConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<v1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<metav1.Time> LastUpdateTime; /*`json:"lastUpdateTime,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
}

public static ж<CertificateSigningRequestConditionApplyConfiguration> CertificateSigningRequestCondition() {
    return Ꮡ(new CertificateSigningRequestConditionApplyConfiguration());
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithType⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, certificatesv1beta1.RequestConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, v1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithReason⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithLastUpdateTime⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastUpdateTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CertificateSigningRequestConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<CertificateSigningRequestConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
