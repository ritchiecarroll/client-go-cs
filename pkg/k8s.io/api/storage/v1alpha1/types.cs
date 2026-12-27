/*
Copyright 2017 The Kubernetes Authors.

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

using v1 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using global::go.k8s.io.apimachinery.pkg.api;

partial class v1alpha1_package {

partial struct VolumeAttachment {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public VolumeAttachmentSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public VolumeAttachmentStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct VolumeAttachmentList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<VolumeAttachment> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct VolumeAttachmentSpec {
    public @string Attacher; /*`json:"attacher" protobuf:"bytes,1,opt,name=attacher"`*/
    public VolumeAttachmentSource Source; /*`json:"source" protobuf:"bytes,2,opt,name=source"`*/
    public @string NodeName; /*`json:"nodeName" protobuf:"bytes,3,opt,name=nodeName"`*/
}

partial struct VolumeAttachmentSource {
    public ж<@string> PersistentVolumeName; /*`json:"persistentVolumeName,omitempty" protobuf:"bytes,1,opt,name=persistentVolumeName"`*/
    public ж<v1.PersistentVolumeSpec> InlineVolumeSpec; /*`json:"inlineVolumeSpec,omitempty" protobuf:"bytes,2,opt,name=inlineVolumeSpec"`*/
}

partial struct VolumeAttachmentStatus {
    public bool Attached; /*`json:"attached" protobuf:"varint,1,opt,name=attached"`*/
    public map<@string, @string> AttachmentMetadata; /*`json:"attachmentMetadata,omitempty" protobuf:"bytes,2,rep,name=attachmentMetadata"`*/
    public ж<VolumeError> AttachError; /*`json:"attachError,omitempty" protobuf:"bytes,3,opt,name=attachError,casttype=VolumeError"`*/
    public ж<VolumeError> DetachError; /*`json:"detachError,omitempty" protobuf:"bytes,4,opt,name=detachError,casttype=VolumeError"`*/
}

partial struct VolumeError {
    public metav1.Time Time; /*`json:"time,omitempty" protobuf:"bytes,1,opt,name=time"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,2,opt,name=message"`*/
    public ж<int32> ErrorCode; /*`json:"errorCode,omitempty" protobuf:"varint,3,opt,name=errorCode"`*/
}

partial struct CSIStorageCapacity {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ж<metav1.LabelSelector> NodeTopology; /*`json:"nodeTopology,omitempty" protobuf:"bytes,2,opt,name=nodeTopology"`*/
    public @string StorageClassName; /*`json:"storageClassName" protobuf:"bytes,3,name=storageClassName"`*/
    public ж<resource.Quantity> Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,4,opt,name=capacity"`*/
    public ж<resource.Quantity> MaximumVolumeSize; /*`json:"maximumVolumeSize,omitempty" protobuf:"bytes,5,opt,name=maximumVolumeSize"`*/
}

partial struct CSIStorageCapacityList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CSIStorageCapacity> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct VolumeAttributesClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public @string DriverName; /*`json:"driverName" protobuf:"bytes,2,opt,name=driverName"`*/
    public map<@string, @string> Parameters; /*`json:"parameters,omitempty" protobuf:"bytes,3,rep,name=parameters"`*/
}

partial struct VolumeAttributesClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<VolumeAttributesClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha1_package
