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

namespace go.k8s.io.client_go.kubernetes.typed.storagemigration;

using context = context_package;
using storagemigrationv1 = global::go.k8s.io.api.storagemigration.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsstoragemigrationv1 = global::go.k8s.io.client_go.applyconfigurations.storagemigration.v1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial interface StorageVersionMigrationsGetter {
    StorageVersionMigrationInterface StorageVersionMigrations();
}

partial interface StorageVersionMigrationInterface {
    (ж<storagemigrationv1.StorageVersionMigration>, error) Create(context.Context ctx, ж<storagemigrationv1.StorageVersionMigration> storageVersionMigration, metav1.CreateOptions opts);
    (ж<storagemigrationv1.StorageVersionMigration>, error) Update(context.Context ctx, ж<storagemigrationv1.StorageVersionMigration> storageVersionMigration, metav1.UpdateOptions opts);
    (ж<storagemigrationv1.StorageVersionMigration>, error) UpdateStatus(context.Context ctx, ж<storagemigrationv1.StorageVersionMigration> storageVersionMigration, metav1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, metav1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, metav1.DeleteOptions opts, metav1.ListOptions listOpts);
    (ж<storagemigrationv1.StorageVersionMigration>, error) Get(context.Context ctx, @string name, metav1.GetOptions opts);
    (ж<storagemigrationv1.StorageVersionMigrationList>, error) List(context.Context ctx, metav1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, metav1.ListOptions opts);
    (ж<storagemigrationv1.StorageVersionMigration> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, metav1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<storagemigrationv1.StorageVersionMigration> result, error err) Apply(context.Context ctx, ж<applyconfigurationsstoragemigrationv1.StorageVersionMigrationApplyConfiguration> storageVersionMigration, metav1.ApplyOptions opts);
    (ж<storagemigrationv1.StorageVersionMigration> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsstoragemigrationv1.StorageVersionMigrationApplyConfiguration> storageVersionMigration, metav1.ApplyOptions opts);
}

partial struct storageVersionMigrations {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.storagemigration.v1_package.StorageVersionMigration>, ж<k8s.io.api.storagemigration.v1_package.StorageVersionMigrationList>, ж<k8s.io.client_go.applyconfigurations.storagemigration.v1_package.StorageVersionMigrationApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storagemigration.v1_package.StorageVersionMigration>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storagemigration.v1_package.StorageVersionMigrationList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storagemigration.v1_package.StorageVersionMigrationApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<storageVersionMigrations> newStorageVersionMigrations(ж<StoragemigrationV1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<storagemigrationv1.StorageVersionMigration>, gentype.objectWithMetaΔshapeDyn<ж<storagemigrationv1.StorageVersionMigration>>>();
    return Ꮡ(new storageVersionMigrations(
        gentype.NewClientWithListAndApply<ж<storagemigrationv1.StorageVersionMigration>, ж<storagemigrationv1.StorageVersionMigrationList>, ж<applyconfigurationsstoragemigrationv1.StorageVersionMigrationApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<storagemigrationv1.StorageVersionMigration>>, gentype.runtimeꓸObjectΔshapeDyn<ж<storagemigrationv1.StorageVersionMigrationList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsstoragemigrationv1.StorageVersionMigrationApplyConfiguration>>>(
            "storageversionmigrations",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newStorageVersionMigrations.func1")] () => Ꮡ(new storagemigrationv1.StorageVersionMigration()),
            [GoFunc("newStorageVersionMigrations.func2")] () => Ꮡ(new storagemigrationv1.StorageVersionMigrationList()),
            evalᴛ2)
    ));
}

} // end v1_package
