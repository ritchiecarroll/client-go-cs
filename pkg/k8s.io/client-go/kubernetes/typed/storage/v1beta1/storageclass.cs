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

namespace go.k8s.io.client_go.kubernetes.typed.storage;

using context = context_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsstoragev1beta1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1beta1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial interface StorageClassesGetter {
    StorageClassInterface StorageClasses();
}

partial interface StorageClassInterface {
    (ж<storagev1beta1.StorageClass>, error) Create(context.Context ctx, ж<storagev1beta1.StorageClass> storageClass, v1.CreateOptions opts);
    (ж<storagev1beta1.StorageClass>, error) Update(context.Context ctx, ж<storagev1beta1.StorageClass> storageClass, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<storagev1beta1.StorageClass>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<storagev1beta1.StorageClassList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<storagev1beta1.StorageClass> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<storagev1beta1.StorageClass> result, error err) Apply(context.Context ctx, ж<applyconfigurationsstoragev1beta1.StorageClassApplyConfiguration> storageClass, v1.ApplyOptions opts);
}

partial struct storageClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.StorageClass>, ж<k8s.io.api.storage.v1beta1_package.StorageClassList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.StorageClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.StorageClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.StorageClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.StorageClassApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<storageClasses> newStorageClasses(ж<StorageV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<storagev1beta1.StorageClass>, gentype.objectWithMetaΔshapeDyn<ж<storagev1beta1.StorageClass>>>();
    return Ꮡ(new storageClasses(
        gentype.NewClientWithListAndApply<ж<storagev1beta1.StorageClass>, ж<storagev1beta1.StorageClassList>, ж<applyconfigurationsstoragev1beta1.StorageClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<storagev1beta1.StorageClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<storagev1beta1.StorageClassList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsstoragev1beta1.StorageClassApplyConfiguration>>>(
            "storageclasses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newStorageClasses.func1")] () => Ꮡ(new storagev1beta1.StorageClass()),
            [GoFunc("newStorageClasses.func2")] () => Ꮡ(new storagev1beta1.StorageClassList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
