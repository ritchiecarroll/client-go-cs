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

partial struct fakePodCertificateRequests {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>, ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequestList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.PodCertificateRequestApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequest>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1beta1_package.PodCertificateRequestList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1beta1_package.PodCertificateRequestApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCertificatesV1beta1> Fake;
}

internal static typedcertificatesv1beta1.PodCertificateRequestInterface newFakePodCertificateRequests(ж<FakeCertificatesV1beta1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("podcertificaterequests");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("PodCertificateRequest");
    return new fakePodCertificateRequestsжPodCertificateRequestInterface(Ꮡ(new fakePodCertificateRequests(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.PodCertificateRequest>, ж<v1beta1.PodCertificateRequestList>, ж<certificatesv1beta1.PodCertificateRequestApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.PodCertificateRequest>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.PodCertificateRequestList>>, gentype.namedObjectΔshapeDyn<ж<certificatesv1beta1.PodCertificateRequestApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakePodCertificateRequests.func1")] () => Ꮡ(new v1beta1.PodCertificateRequest()),
            [GoFunc("newFakePodCertificateRequests.func2")] () => Ꮡ(new v1beta1.PodCertificateRequestList()),
            [GoFunc("newFakePodCertificateRequests.func3")] (ж<v1beta1.PodCertificateRequestList> dst, ж<v1beta1.PodCertificateRequestList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakePodCertificateRequests.func4")] (ж<v1beta1.PodCertificateRequestList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakePodCertificateRequests.func5")] (ж<v1beta1.PodCertificateRequestList> list, slice<ж<v1beta1.PodCertificateRequest>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
