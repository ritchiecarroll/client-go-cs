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

namespace go.k8s.io.client_go.kubernetes.typed.apiserverinternal;

using context = context_package;
using apiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsapiserverinternalv1alpha1 = global::go.k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface StorageVersionsGetter {
    StorageVersionInterface StorageVersions();
}

partial interface StorageVersionInterface {
    (ж<apiserverinternalv1alpha1.StorageVersion>, error) Create(context.Context ctx, ж<apiserverinternalv1alpha1.StorageVersion> storageVersion, v1.CreateOptions opts);
    (ж<apiserverinternalv1alpha1.StorageVersion>, error) Update(context.Context ctx, ж<apiserverinternalv1alpha1.StorageVersion> storageVersion, v1.UpdateOptions opts);
    (ж<apiserverinternalv1alpha1.StorageVersion>, error) UpdateStatus(context.Context ctx, ж<apiserverinternalv1alpha1.StorageVersion> storageVersion, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<apiserverinternalv1alpha1.StorageVersion>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<apiserverinternalv1alpha1.StorageVersionList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<apiserverinternalv1alpha1.StorageVersion> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<apiserverinternalv1alpha1.StorageVersion> result, error err) Apply(context.Context ctx, ж<applyconfigurationsapiserverinternalv1alpha1.StorageVersionApplyConfiguration> storageVersion, v1.ApplyOptions opts);
    (ж<apiserverinternalv1alpha1.StorageVersion> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsapiserverinternalv1alpha1.StorageVersionApplyConfiguration> storageVersion, v1.ApplyOptions opts);
}

partial struct storageVersions {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>, ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersionList>, ж<k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package.StorageVersionApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersion>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.apiserverinternal.v1alpha1_package.StorageVersionList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.apiserverinternal.v1alpha1_package.StorageVersionApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<storageVersions> newStorageVersions(ж<InternalV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<apiserverinternalv1alpha1.StorageVersion>, gentype.objectWithMetaΔshapeDyn<ж<apiserverinternalv1alpha1.StorageVersion>>>();
    return Ꮡ(new storageVersions(
        gentype.NewClientWithListAndApply<ж<apiserverinternalv1alpha1.StorageVersion>, ж<apiserverinternalv1alpha1.StorageVersionList>, ж<applyconfigurationsapiserverinternalv1alpha1.StorageVersionApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<apiserverinternalv1alpha1.StorageVersion>>, gentype.runtimeꓸObjectΔshapeDyn<ж<apiserverinternalv1alpha1.StorageVersionList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsapiserverinternalv1alpha1.StorageVersionApplyConfiguration>>>(
            "storageversions",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newStorageVersions.func1")] () => Ꮡ(new apiserverinternalv1alpha1.StorageVersion()),
            [GoFunc("newStorageVersions.func2")] () => Ꮡ(new apiserverinternalv1alpha1.StorageVersionList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
