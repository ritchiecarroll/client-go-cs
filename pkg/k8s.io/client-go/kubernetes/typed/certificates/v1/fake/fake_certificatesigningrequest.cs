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

namespace go.k8s.io.client_go.kubernetes.typed.certificates.v1;

using context = context_package;
using v1 = global::go.k8s.io.api.certificates.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using certificatesv1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcertificatesv1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1_package;
using testing = global::go.k8s.io.client_go.testing_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using global::go.k8s.io.client_go;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class fake_package {

partial struct fakeCertificateSigningRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequest>, ж<k8s.io.api.certificates.v1_package.CertificateSigningRequestList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.CertificateSigningRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1_package.CertificateSigningRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1_package.CertificateSigningRequestApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCertificatesV1> Fake;
}

internal static typedcertificatesv1.CertificateSigningRequestInterface newFakeCertificateSigningRequests(ж<FakeCertificatesV1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1.SchemeGroupVersion.WithResource("certificatesigningrequests");
    var evalᴛ2 = v1.SchemeGroupVersion.WithKind("CertificateSigningRequest");
    return new fakeCertificateSigningRequestsжCertificateSigningRequestInterface(Ꮡ(new fakeCertificateSigningRequests(
        gentype.NewFakeClientWithListAndApply<ж<v1.CertificateSigningRequest>, ж<v1.CertificateSigningRequestList>, ж<certificatesv1.CertificateSigningRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1.CertificateSigningRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1.CertificateSigningRequestList>>, gentype.namedObjectΔshapeDyn<ж<certificatesv1.CertificateSigningRequestApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCertificateSigningRequests.func1")] () => Ꮡ(new v1.CertificateSigningRequest()),
            [GoFunc("newFakeCertificateSigningRequests.func2")] () => Ꮡ(new v1.CertificateSigningRequestList()),
            [GoFunc("newFakeCertificateSigningRequests.func3")] (ж<v1.CertificateSigningRequestList> dst, ж<v1.CertificateSigningRequestList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCertificateSigningRequests.func4")] (ж<v1.CertificateSigningRequestList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCertificateSigningRequests.func5")] (ж<v1.CertificateSigningRequestList> list, slice<ж<v1.CertificateSigningRequest>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

internal static (ж<v1.CertificateSigningRequest> result, error err) UpdateApproval⁔(/*this*/ ref fakeCertificateSigningRequests c, context.Context ctx, @string certificateSigningRequestName, ж<v1.CertificateSigningRequest> certificateSigningRequest, metav1.UpdateOptions opts) {
    error err = default;

    var emptyResult = Ꮡ(new v1.CertificateSigningRequest());
    var evalᴛ1 = c.Resource();
    var evalᴛ2 = testing.NewRootUpdateSubresourceActionWithOptions(evalᴛ1, "approval", new v1.CertificateSigningRequestжObject(certificateSigningRequest), opts);
    (var obj, err) = c.Fake.Value.Fake.Invokes(new testing_UpdateActionImplᴠAction(evalᴛ2), new v1.CertificateSigningRequestжObject(emptyResult));
    if (obj == nil) {
        return (emptyResult, err);
    }
    return (obj._<runtime.Object, ж<v1.CertificateSigningRequest>>(), err);
}

} // end fake_package
