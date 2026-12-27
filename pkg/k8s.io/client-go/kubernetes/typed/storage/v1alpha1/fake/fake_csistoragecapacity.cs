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

namespace go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1;

using v1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using storagev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedstoragev1alpha1 = global::go.k8s.io.client_go.kubernetes.typed.storage.v1alpha1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeCSIStorageCapacities {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>, ж<k8s.io.api.storage.v1alpha1_package.CSIStorageCapacityList>, ж<k8s.io.client_go.applyconfigurations.storage.v1alpha1_package.CSIStorageCapacityApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1alpha1_package.CSIStorageCapacity>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1alpha1_package.CSIStorageCapacityList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1alpha1_package.CSIStorageCapacityApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1alpha1> Fake;
}

internal static typedstoragev1alpha1.CSIStorageCapacityInterface newFakeCSIStorageCapacities(ж<FakeStorageV1alpha1> Ꮡfake, @string @namespace) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1alpha1.SchemeGroupVersion.WithResource("csistoragecapacities");
    var evalᴛ2 = v1alpha1.SchemeGroupVersion.WithKind("CSIStorageCapacity");
    return new fakeCSIStorageCapacitiesжCSIStorageCapacityInterface(Ꮡ(new fakeCSIStorageCapacities(
        gentype.NewFakeClientWithListAndApply<ж<v1alpha1.CSIStorageCapacity>, ж<v1alpha1.CSIStorageCapacityList>, ж<storagev1alpha1.CSIStorageCapacityApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1alpha1.CSIStorageCapacity>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1alpha1.CSIStorageCapacityList>>, gentype.namedObjectΔshapeDyn<ж<storagev1alpha1.CSIStorageCapacityApplyConfiguration>>>(
            fake.Fake,
            @namespace,
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCSIStorageCapacities.func1")] () => Ꮡ(new v1alpha1.CSIStorageCapacity()),
            [GoFunc("newFakeCSIStorageCapacities.func2")] () => Ꮡ(new v1alpha1.CSIStorageCapacityList()),
            [GoFunc("newFakeCSIStorageCapacities.func3")] (ж<v1alpha1.CSIStorageCapacityList> dst, ж<v1alpha1.CSIStorageCapacityList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCSIStorageCapacities.func4")] (ж<v1alpha1.CSIStorageCapacityList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCSIStorageCapacities.func5")] (ж<v1alpha1.CSIStorageCapacityList> list, slice<ж<v1alpha1.CSIStorageCapacity>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
