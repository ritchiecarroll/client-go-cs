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

namespace go.k8s.io.client_go.kubernetes.typed.storage.v1beta1;

using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using storagev1beta1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedstoragev1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeStorageClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.StorageClass>, ж<k8s.io.api.storage.v1beta1_package.StorageClassList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.StorageClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.StorageClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.StorageClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.StorageClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1beta1> Fake;
}

internal static typedstoragev1beta1.StorageClassInterface newFakeStorageClasses(ж<FakeStorageV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("storageclasses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("StorageClass");
    return new fakeStorageClassesжStorageClassInterface(Ꮡ(new fakeStorageClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.StorageClass>, ж<v1beta1.StorageClassList>, ж<storagev1beta1.StorageClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.StorageClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.StorageClassList>>, gentype.namedObjectΔshapeDyn<ж<storagev1beta1.StorageClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeStorageClasses.func1")] () => Ꮡ(new v1beta1.StorageClass()),
            [GoFunc("newFakeStorageClasses.func2")] () => Ꮡ(new v1beta1.StorageClassList()),
            [GoFunc("newFakeStorageClasses.func3")] (ж<v1beta1.StorageClassList> dst, ж<v1beta1.StorageClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeStorageClasses.func4")] (ж<v1beta1.StorageClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeStorageClasses.func5")] (ж<v1beta1.StorageClassList> list, slice<ж<v1beta1.StorageClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
