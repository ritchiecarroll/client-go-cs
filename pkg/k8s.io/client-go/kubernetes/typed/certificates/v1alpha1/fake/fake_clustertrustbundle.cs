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

namespace go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.certificates.v1alpha1_package;
using certificatesv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.certificates.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedcertificatesv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.certificates.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeClusterTrustBundles {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>, ж<k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundleList>, ж<k8s.io.client_go.applyconfigurations.certificates.v1alpha1_package.ClusterTrustBundleApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundle>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.certificates.v1alpha1_package.ClusterTrustBundleList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.certificates.v1alpha1_package.ClusterTrustBundleApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeCertificatesV1alpha1> Fake;
}

internal static typedcertificatesv1alpha1.ClusterTrustBundleInterface newFakeClusterTrustBundles(ж<FakeCertificatesV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("clustertrustbundles");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("ClusterTrustBundle");
    return new fakeClusterTrustBundlesжClusterTrustBundleInterface(Ꮡ(new fakeClusterTrustBundles(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.ClusterTrustBundle>, ж<v1alpha1.ClusterTrustBundleList>, ж<certificatesv1alpha1.ClusterTrustBundleApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.ClusterTrustBundle>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.ClusterTrustBundleList>>, gentype.namedObjectΔshapeDyn<ж<certificatesv1alpha1.ClusterTrustBundleApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeClusterTrustBundles.func1")] () => Ꮡ(new v1alpha1.ClusterTrustBundle()),
            [GoFunc("newFakeClusterTrustBundles.func2")] () => Ꮡ(new v1alpha1.ClusterTrustBundleList()),
            [GoFunc("newFakeClusterTrustBundles.func3")] (ж<v1alpha1.ClusterTrustBundleList> dst, ж<v1alpha1.ClusterTrustBundleList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeClusterTrustBundles.func4")] (ж<v1alpha1.ClusterTrustBundleList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeClusterTrustBundles.func5")] (ж<v1alpha1.ClusterTrustBundleList> list, slice<ж<v1alpha1.ClusterTrustBundle>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
