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

partial struct fakeCSIDrivers {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.CSIDriver>, ж<k8s.io.api.storage.v1beta1_package.CSIDriverList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.CSIDriverApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.CSIDriver>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.CSIDriverList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.CSIDriverApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1beta1> Fake;
}

internal static typedstoragev1beta1.CSIDriverInterface newFakeCSIDrivers(ж<FakeStorageV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("csidrivers");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("CSIDriver");
    return new fakeCSIDriversжCSIDriverInterface(Ꮡ(new fakeCSIDrivers(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.CSIDriver>, ж<v1beta1.CSIDriverList>, ж<storagev1beta1.CSIDriverApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.CSIDriver>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.CSIDriverList>>, gentype.namedObjectΔshapeDyn<ж<storagev1beta1.CSIDriverApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeCSIDrivers.func1")] () => Ꮡ(new v1beta1.CSIDriver()),
            [GoFunc("newFakeCSIDrivers.func2")] () => Ꮡ(new v1beta1.CSIDriverList()),
            [GoFunc("newFakeCSIDrivers.func3")] (ж<v1beta1.CSIDriverList> dst, ж<v1beta1.CSIDriverList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeCSIDrivers.func4")] (ж<v1beta1.CSIDriverList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeCSIDrivers.func5")] (ж<v1beta1.CSIDriverList> list, slice<ж<v1beta1.CSIDriver>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
