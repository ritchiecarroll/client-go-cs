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

namespace go.k8s.io.client_go.informers.storage;

using internalinterfaces = global::go.k8s.io.client_go.informers.internalinterfaces_package;

partial class v1beta1_package {

partial interface Interface {
    TypedCSIDriverInformer CSIDrivers();
    TypedCSINodeInformer CSINodes();
    TypedCSIStorageCapacityInformer CSIStorageCapacities();
    TypedStorageClassInformer StorageClasses();
    TypedVolumeAttachmentInformer VolumeAttachments();
    TypedVolumeAttributesClassInformer VolumeAttributesClasses();
}

partial struct version {
    internal internalinterfaces.SharedInformerFactory factory;
    internal @string @namespace;
    internal internalinterfaces.TweakListOptionsFunc tweakListOptions;
}

public static Interface New(internalinterfaces.SharedInformerFactory f, @string @namespace, internalinterfaces.TweakListOptionsFunc tweakListOptions) {
    return new versionжInterface(Ꮡ(new version(factory: f, @namespace: @namespace, tweakListOptions: tweakListOptions)));
}

internal static TypedCSIDriverInformer CSIDrivers⁔(/*this*/ ref version v) {
    return new cSIDriverInformerжTypedCSIDriverInformer(Ꮡ(new cSIDriverInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedCSINodeInformer CSINodes⁔(/*this*/ ref version v) {
    return new cSINodeInformerжTypedCSINodeInformer(Ꮡ(new cSINodeInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedCSIStorageCapacityInformer CSIStorageCapacities⁔(/*this*/ ref version v) {
    return new cSIStorageCapacityInformerжTypedCSIStorageCapacityInformer(Ꮡ(new cSIStorageCapacityInformer(factory: v.factory, @namespace: v.@namespace, tweakListOptions: v.tweakListOptions)));
}

internal static TypedStorageClassInformer StorageClasses⁔(/*this*/ ref version v) {
    return new storageClassInformerжTypedStorageClassInformer(Ꮡ(new storageClassInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedVolumeAttachmentInformer VolumeAttachments⁔(/*this*/ ref version v) {
    return new volumeAttachmentInformerжTypedVolumeAttachmentInformer(Ꮡ(new volumeAttachmentInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

internal static TypedVolumeAttributesClassInformer VolumeAttributesClasses⁔(/*this*/ ref version v) {
    return new volumeAttributesClassInformerжTypedVolumeAttributesClassInformer(Ꮡ(new volumeAttributesClassInformer(factory: v.factory, tweakListOptions: v.tweakListOptions)));
}

} // end v1beta1_package
