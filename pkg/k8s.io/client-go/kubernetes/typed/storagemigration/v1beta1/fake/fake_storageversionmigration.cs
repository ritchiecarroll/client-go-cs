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

namespace go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1;

using v1beta1 = global::go.k8s.io.api.storagemigration.v1beta1_package;
using storagemigrationv1beta1 = global::go.k8s.io.client_go.applyconfigurations.storagemigration.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using typedstoragemigrationv1beta1 = global::go.k8s.io.client_go.kubernetes.typed.storagemigration.v1beta1_package;
using global::go.k8s.io.apimachinery.pkg.runtime;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using testing = global::go.k8s.io.client_go.testing_package;

partial class fake_package {

partial struct fakeStorageVersionMigrations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>, ж<k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigrationList>, ж<k8s.io.client_go.applyconfigurations.storagemigration.v1beta1_package.StorageVersionMigrationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storagemigration.v1beta1_package.StorageVersionMigrationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storagemigration.v1beta1_package.StorageVersionMigrationApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStoragemigrationV1beta1> Fake;
}

internal static typedstoragemigrationv1beta1.StorageVersionMigrationInterface newFakeStorageVersionMigrations(ж<FakeStoragemigrationV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("storageversionmigrations");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("StorageVersionMigration");
    return new fakeStorageVersionMigrationsжStorageVersionMigrationInterface(Ꮡ(new fakeStorageVersionMigrations(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.StorageVersionMigration>, ж<v1beta1.StorageVersionMigrationList>, ж<storagemigrationv1beta1.StorageVersionMigrationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.StorageVersionMigration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.StorageVersionMigrationList>>, gentype.namedObjectΔshapeDyn<ж<storagemigrationv1beta1.StorageVersionMigrationApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeStorageVersionMigrations.func1")] () => Ꮡ(new v1beta1.StorageVersionMigration()),
            [GoFunc("newFakeStorageVersionMigrations.func2")] () => Ꮡ(new v1beta1.StorageVersionMigrationList()),
            [GoFunc("newFakeStorageVersionMigrations.func3")] (ж<v1beta1.StorageVersionMigrationList> dst, ж<v1beta1.StorageVersionMigrationList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeStorageVersionMigrations.func4")] (ж<v1beta1.StorageVersionMigrationList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeStorageVersionMigrations.func5")] (ж<v1beta1.StorageVersionMigrationList> list, slice<ж<v1beta1.StorageVersionMigration>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
