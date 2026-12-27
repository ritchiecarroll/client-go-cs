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

partial struct fakeVolumeAttachments {
    /*embed*/ public ж<global::go.k8s.io.client_go.gentype_package.FakeClientWithListAndApply<ж<k8s.io.api.storage.v1beta1_package.VolumeAttachment>, ж<k8s.io.api.storage.v1beta1_package.VolumeAttachmentList>, ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttachmentApplyConfiguration>, k8s.io.client_go.gentype_package.objectWithMetaΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttachment>>, k8s.io.client_go.gentype_package.runtimeꓸObjectΔshapeDyn<ж<k8s.io.api.storage.v1beta1_package.VolumeAttachmentList>>, k8s.io.client_go.gentype_package.namedObjectΔshapeDyn<ж<k8s.io.client_go.applyconfigurations.storage.v1beta1_package.VolumeAttachmentApplyConfiguration>>>> FakeClientWithListAndApply;
    public ж<FakeStorageV1beta1> Fake;
}

internal static typedstoragev1beta1.VolumeAttachmentInterface newFakeVolumeAttachments(ж<FakeStorageV1beta1> Ꮡfake) {
    ref var fake = ref Ꮡfake.DerefOrNull();

    var evalᴛ1 = v1beta1.SchemeGroupVersion.WithResource("volumeattachments");
    var evalᴛ2 = v1beta1.SchemeGroupVersion.WithKind("VolumeAttachment");
    return new fakeVolumeAttachmentsжVolumeAttachmentInterface(Ꮡ(new fakeVolumeAttachments(
        gentype.NewFakeClientWithListAndApply<ж<v1beta1.VolumeAttachment>, ж<v1beta1.VolumeAttachmentList>, ж<storagev1beta1.VolumeAttachmentApplyConfiguration>, gentype.objectWithMetaΔshapeDyn<ж<v1beta1.VolumeAttachment>>, gentype.runtimeꓸObjectΔshapeDyn<ж<v1beta1.VolumeAttachmentList>>, gentype.namedObjectΔshapeDyn<ж<storagev1beta1.VolumeAttachmentApplyConfiguration>>>(
            fake.Fake,
            "",
            evalᴛ1,
            evalᴛ2,
            [GoFunc("newFakeVolumeAttachments.func1")] () => Ꮡ(new v1beta1.VolumeAttachment()),
            [GoFunc("newFakeVolumeAttachments.func2")] () => Ꮡ(new v1beta1.VolumeAttachmentList()),
            [GoFunc("newFakeVolumeAttachments.func3")] (ж<v1beta1.VolumeAttachmentList> dst, ж<v1beta1.VolumeAttachmentList> src) => {
                dst.ListMeta = src.ListMeta;
            },
            [GoFunc("newFakeVolumeAttachments.func4")] (ж<v1beta1.VolumeAttachmentList> list) => gentype.ToPointerSlice(list.Items),
            [GoFunc("newFakeVolumeAttachments.func5")] (ж<v1beta1.VolumeAttachmentList> list, slice<ж<v1beta1.VolumeAttachment>> items) => {
                list.Items = gentype.FromPointerSlice(items);
            }),
        Ꮡfake
    )));
}

} // end fake_package
