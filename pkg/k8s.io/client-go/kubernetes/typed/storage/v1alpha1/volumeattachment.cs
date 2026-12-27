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
using storagev1alpha1 = global::go.k8s.io.api.storage.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using watch = global::go.k8s.io.apimachinery.pkg.watch_package;
using applyconfigurationsstoragev1alpha1 = global::go.k8s.io.client_go.applyconfigurations.storage.v1alpha1_package;
using gentype = global::go.k8s.io.client_go.gentype_package;
using scheme = global::go.k8s.io.client_go.kubernetes.scheme_package;
using rest = global::go.k8s.io.client_go.rest_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1alpha1_package {

partial interface VolumeAttachmentsGetter {
    VolumeAttachmentInterface VolumeAttachments();
}

partial interface VolumeAttachmentInterface {
    (ж<storagev1alpha1.VolumeAttachment>, error) Create(context.Context ctx, ж<storagev1alpha1.VolumeAttachment> volumeAttachment, v1.CreateOptions opts);
    (ж<storagev1alpha1.VolumeAttachment>, error) Update(context.Context ctx, ж<storagev1alpha1.VolumeAttachment> volumeAttachment, v1.UpdateOptions opts);
    (ж<storagev1alpha1.VolumeAttachment>, error) UpdateStatus(context.Context ctx, ж<storagev1alpha1.VolumeAttachment> volumeAttachment, v1.UpdateOptions opts);
    error Delete(context.Context ctx, @string name, v1.DeleteOptions opts);
    error DeleteCollection(context.Context ctx, v1.DeleteOptions opts, v1.ListOptions listOpts);
    (ж<storagev1alpha1.VolumeAttachment>, error) Get(context.Context ctx, @string name, v1.GetOptions opts);
    (ж<storagev1alpha1.VolumeAttachmentList>, error) List(context.Context ctx, v1.ListOptions opts);
    (watch.Interface, error) Watch(context.Context ctx, v1.ListOptions opts);
    (ж<storagev1alpha1.VolumeAttachment> result, error err) Patch(context.Context ctx, @string name, types.PatchType pt, slice<byte> data, v1.PatchOptions opts, params ꓸꓸꓸstring subresourcesʗp);
    (ж<storagev1alpha1.VolumeAttachment> result, error err) Apply(context.Context ctx, ж<applyconfigurationsstoragev1alpha1.VolumeAttachmentApplyConfiguration> volumeAttachment, v1.ApplyOptions opts);
    (ж<storagev1alpha1.VolumeAttachment> result, error err) ApplyStatus(context.Context ctx, ж<applyconfigurationsstoragev1alpha1.VolumeAttachmentApplyConfiguration> volumeAttachment, v1.ApplyOptions opts);
}

partial struct volumeAttachments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.ClientWithListAndApply<ж<k8s.io.api.storage.v1alpha1_package.VolumeAttachment>, ж<k8s.io.api.storage.v1alpha1_package.VolumeAttachmentList>, ж<k8s.io.client_go.applyconfigurations.storage.v1alpha1_package.VolumeAttachmentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1alpha1_package.VolumeAttachment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1alpha1_package.VolumeAttachmentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1alpha1_package.VolumeAttachmentApplyConfiguration>>>> ClientWithListAndApply;
}

internal static ж<volumeAttachments> newVolumeAttachments(ж<StorageV1alpha1Client> c) {
    var evalᴛ1 = c.RESTClient();
    var evalᴛ2 = gentype.PrefersProtobuf<ж<storagev1alpha1.VolumeAttachment>, gentype.objectWithMetaΔshapeDyn<ж<storagev1alpha1.VolumeAttachment>>>();
    return Ꮡ(new volumeAttachments(
        gentype.NewClientWithListAndApply<ж<storagev1alpha1.VolumeAttachment>, ж<storagev1alpha1.VolumeAttachmentList>, ж<applyconfigurationsstoragev1alpha1.VolumeAttachmentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<storagev1alpha1.VolumeAttachment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<storagev1alpha1.VolumeAttachmentList>>, gentype.namedObjectΔshapeDyn<ж<applyconfigurationsstoragev1alpha1.VolumeAttachmentApplyConfiguration>>>(
            "volumeattachments",
            evalᴛ1,
            scheme.ParameterCodec,
            "",
            [GoFunc("newVolumeAttachments.func1")] () => Ꮡ(new storagev1alpha1.VolumeAttachment()),
            [GoFunc("newVolumeAttachments.func2")] () => Ꮡ(new storagev1alpha1.VolumeAttachmentList()),
            evalᴛ2)
    ));
}

} // end v1alpha1_package
