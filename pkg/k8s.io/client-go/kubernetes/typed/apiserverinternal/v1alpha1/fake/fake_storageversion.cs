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

namespace go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedapiserverinternalv1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.apiserverinternal.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeStorageVersions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersionList>, ж<k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package.StorageVersionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package.StorageVersionApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeInternalV1alpha1> Fake;
}

internal static typedapiserverinternalv1alpha1.StorageVersionInterface newFakeStorageVersions(ж<FakeInternalV1alpha1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("storageversions");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("StorageVersion");
    return new fakeStorageVersionsжStorageVersionInterface(Ꮡ(new fakeStorageVersions(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.StorageVersion>, ж<v1alpha1.StorageVersionList>, ж<apiserverinternalv1alpha1.StorageVersionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.StorageVersion>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.StorageVersionList>>, gentype.namedObjectΔshapeDyn<ж<apiserverinternalv1alpha1.StorageVersionApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeStorageVersions.func1")] () => Ꮡ(new v1alpha1.StorageVersion()),
            [GoFunc("newFakeStorageVersions.func2")] () => Ꮡ(new v1alpha1.StorageVersionList()),
            [GoFunc("newFakeStorageVersions.func3")] (ж<v1alpha1.StorageVersionList> dst, ж<v1alpha1.StorageVersionList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeStorageVersions.func4")] (ж<v1alpha1.StorageVersionList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeStorageVersions.func5")] (ж<v1alpha1.StorageVersionList> list, slice<ж<v1alpha1.StorageVersion>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
