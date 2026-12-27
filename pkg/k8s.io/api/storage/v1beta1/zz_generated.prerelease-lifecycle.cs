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

namespace go.k8s.io.api.storage;

using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;

partial class v1beta1_package {

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIDriver @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSIDriver @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSIDriver @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSIDriver");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSIDriver @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIDriverList @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSIDriverList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSIDriverList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSIDriverList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSIDriverList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSINode @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSINode @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSINode @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSINode");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSINode @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSINodeList @in) {
    return (1, 14);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSINodeList @in) {
    return (1, 17);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSINodeList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSINode");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSINodeList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIStorageCapacity @in) {
    return (1, 21);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSIStorageCapacity @in) {
    return (1, 24);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSIStorageCapacity @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSIStorageCapacity");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSIStorageCapacity @in) {
    return (1, 27);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref CSIStorageCapacityList @in) {
    return (1, 21);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref CSIStorageCapacityList @in) {
    return (1, 24);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref CSIStorageCapacityList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "CSIStorageCapacityList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref CSIStorageCapacityList @in) {
    return (1, 27);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StorageClass @in) {
    return (1, 4);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref StorageClass @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref StorageClass @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "StorageClass");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref StorageClass @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref StorageClassList @in) {
    return (1, 4);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref StorageClassList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref StorageClassList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "StorageClassList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref StorageClassList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttachment @in) {
    return (1, 10);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref VolumeAttachment @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref VolumeAttachment @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "VolumeAttachment");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref VolumeAttachment @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttachmentList @in) {
    return (1, 10);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref VolumeAttachmentList @in) {
    return (1, 19);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref VolumeAttachmentList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "VolumeAttachmentList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref VolumeAttachmentList @in) {
    return (1, 22);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttributesClass @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref VolumeAttributesClass @in) {
    return (1, 34);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref VolumeAttributesClass @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "VolumeAttributesClass");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref VolumeAttributesClass @in) {
    return (1, 37);
}

internal static (nint major, nint minor) APILifecycleIntroduced⁔(/*this*/ ref VolumeAttributesClassList @in) {
    return (1, 31);
}

internal static (nint major, nint minor) APILifecycleDeprecated⁔(/*this*/ ref VolumeAttributesClassList @in) {
    return (1, 34);
}

internal static schema.GroupVersionKind APILifecycleReplacement⁔(/*this*/ ref VolumeAttributesClassList @in) {
    return new schema.GroupVersionKind(Group: "storage.k8s.io", Version: "v1", Kind: "VolumeAttributesClassList");
}

internal static (nint major, nint minor) APILifecycleRemoved⁔(/*this*/ ref VolumeAttributesClassList @in) {
    return (1, 37);
}

} // end v1beta1_package
