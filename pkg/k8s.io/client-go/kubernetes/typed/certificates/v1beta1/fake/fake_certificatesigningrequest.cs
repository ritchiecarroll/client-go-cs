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

namespace go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1;

using v1beta1 = global::go.k8s.io.api.certificates.v1beta1_package;
using certificatesv1beta1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcertificatesv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeCertificateSigningRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>, ж<k8s.io.api.certificates.v1beta1_package.CertificateSigningRequestList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.CertificateSigningRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.CertificateSigningRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.CertificateSigningRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.CertificateSigningRequestApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCertificatesV1beta1> Fake;
}

internal static typedcertificatesv1beta1.CertificateSigningRequestInterface newFakeCertificateSigningRequests(ж<FakeCertificatesV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("certificatesigningrequests");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("CertificateSigningRequest");
    return new fakeCertificateSigningRequestsжCertificateSigningRequestInterface(Ꮡ(new fakeCertificateSigningRequests(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.CertificateSigningRequest>, ж<v1beta1.CertificateSigningRequestList>, ж<certificatesv1beta1.CertificateSigningRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.CertificateSigningRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.CertificateSigningRequestList>>, gentype.namedObjectΔshapeDyn<ж<certificatesv1beta1.CertificateSigningRequestApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCertificateSigningRequests.func1")] () => Ꮡ(new v1beta1.CertificateSigningRequest()),
            [GoFunc("newFakeCertificateSigningRequests.func2")] () => Ꮡ(new v1beta1.CertificateSigningRequestList()),
            [GoFunc("newFakeCertificateSigningRequests.func3")] (ж<v1beta1.CertificateSigningRequestList> dst, ж<v1beta1.CertificateSigningRequestList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCertificateSigningRequests.func4")] (ж<v1beta1.CertificateSigningRequestList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCertificateSigningRequests.func5")] (ж<v1beta1.CertificateSigningRequestList> list, slice<ж<v1beta1.CertificateSigningRequest>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
