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

partial struct fakeVolumeAttributesClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClass>, ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClassList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttributesClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttributesClassApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1beta1> Fake;
}

internal static typedstoragev1beta1.VolumeAttributesClassInterface newFakeVolumeAttributesClasses(ж<FakeStorageV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("volumeattributesclasses");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("VolumeAttributesClass");
    return new fakeVolumeAttributesClassesжVolumeAttributesClassInterface(Ꮡ(new fakeVolumeAttributesClasses(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.VolumeAttributesClass>, ж<v1beta1.VolumeAttributesClassList>, ж<storagev1beta1.VolumeAttributesClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.VolumeAttributesClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.VolumeAttributesClassList>>, gentype.namedObjectΔshapeDyn<ж<storagev1beta1.VolumeAttributesClassApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeVolumeAttributesClasses.func1")] () => Ꮡ(new v1beta1.VolumeAttributesClass()),
            [GoFunc("newFakeVolumeAttributesClasses.func2")] () => Ꮡ(new v1beta1.VolumeAttributesClassList()),
            [GoFunc("newFakeVolumeAttributesClasses.func3")] (ж<v1beta1.VolumeAttributesClassList> dst, ж<v1beta1.VolumeAttributesClassList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeVolumeAttributesClasses.func4")] (ж<v1beta1.VolumeAttributesClassList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeVolumeAttributesClasses.func5")] (ж<v1beta1.VolumeAttributesClassList> list, slice<ж<v1beta1.VolumeAttributesClass>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
