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

partial interface VolumeAttributesClassesGetter {
    VolumeAttributesClassInterface VolumeAttributesClasses();
}

partial interface VolumeAttributesClassInterface {
    (ж<storagev1beta1.VolumeAttributesClass>, error) Create(context.Context ctx, ж<storagev1beta1.VolumeAttributesClass> volumeAttributesClass, v1.CreateOptions opts);
    (ж<storagev1beta1.VolumeAttributesClass>, error) Update(context.Context ctx, ж<storagev1beta1.VolumeAttributesClass> volumeAttributesClass, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<storagev1beta1.VolumeAttributesClass>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<storagev1beta1.VolumeAttributesClassList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<storagev1beta1.VolumeAttributesClass> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<storagev1beta1.VolumeAttributesClass> result, error err) Apply(context.Context ctx, ж<applyconfigurationsstoragev1beta1.VolumeAttributesClassApplyConfiguration> volumeAttributesClass, v1.ApplyOptions opts);
}

partial struct volumeAttributesClasses {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClass>, ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClassList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttributesClassApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClass>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttributesClassList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttributesClassApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<volumeAttributesClasses> newVolumeAttributesClasses(ж<StorageV1beta1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<storagev1beta1.VolumeAttributesClass>, gentype.objectWithMetaΔshapeDyn<ж<storagev1beta1.VolumeAttributesClass>>>();
    return Ꮡ(new volumeAttributesClasses(
        gentype.NewClientWithListAndApply<ж<storagev1beta1.VolumeAttributesClass>, ж<storagev1beta1.VolumeAttributesClassList>, ж<applyconfigurationsstoragev1beta1.VolumeAttributesClassApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<storagev1beta1.VolumeAttributesClass>>, gentype.runtimeꓸObjectΔshapeDyn<ж<storagev1beta1.VolumeAttributesClassList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsstoragev1beta1.VolumeAttributesClassApplyConfiguration>>>(
            "volumeattributesclasses",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newVolumeAttributesClasses.func1")] () => Ꮡ(new storagev1beta1.VolumeAttributesClass()),
            [GoFunc("newVolumeAttributesClasses.func2")] () => Ꮡ(new storagev1beta1.VolumeAttributesClassList()),
            evalᴛ2)
    ));
}

} // end v1beta1_package
