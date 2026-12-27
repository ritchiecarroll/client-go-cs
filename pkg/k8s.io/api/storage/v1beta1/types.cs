/*
Copyright 2016 The Kubernetes Authors.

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

partial class v1beta1_package {

partial struct StorageClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public @string Provisioner; /*`json:"provisioner" protobuf:"bytes,2,opt,name=provisioner"`*/
    public map<@string, @string> Parameters; /*`json:"parameters,omitempty" protobuf:"bytes,3,rep,name=parameters"`*/
    public ж<v1.PersistentVolumeReclaimPolicy> ReclaimPolicy; /*`json:"reclaimPolicy,omitempty" protobuf:"bytes,4,opt,name=reclaimPolicy,casttype=k8s.io/api/core/v1.PersistentVolumeReclaimPolicy"`*/
    public slice<@string> MountOptions; /*`json:"mountOptions,omitempty" protobuf:"bytes,5,opt,name=mountOptions"`*/
    public ж<bool> AllowVolumeExpansion; /*`json:"allowVolumeExpansion,omitempty" protobuf:"varint,6,opt,name=allowVolumeExpansion"`*/
    public ж<VolumeBindingMode> VolumeBindingMode; /*`json:"volumeBindingMode,omitempty" protobuf:"bytes,7,opt,name=volumeBindingMode"`*/
    public slice<v1.TopologySelectorTerm> AllowedTopologies; /*`json:"allowedTopologies,omitempty" protobuf:"bytes,8,rep,name=allowedTopologies"`*/
}

partial struct StorageClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<StorageClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct VolumeBindingMode /*@string*/;

public static readonly VolumeBindingMode VolumeBindingImmediate = "Immediate"u8;
public static readonly VolumeBindingMode VolumeBindingWaitForFirstConsumer = "WaitForFirstConsumer"u8;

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

partial struct CSIDriver {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CSIDriverSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct CSIDriverList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CSIDriver> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct CSIDriverSpec {
    public ж<bool> AttachRequired; /*`json:"attachRequired,omitempty" protobuf:"varint,1,opt,name=attachRequired"`*/
    public ж<bool> PodInfoOnMount; /*`json:"podInfoOnMount,omitempty" protobuf:"bytes,2,opt,name=podInfoOnMount"`*/
    public slice<VolumeLifecycleMode> VolumeLifecycleModes; /*`json:"volumeLifecycleModes,omitempty" protobuf:"bytes,3,opt,name=volumeLifecycleModes"`*/
    public ж<bool> StorageCapacity; /*`json:"storageCapacity,omitempty" protobuf:"bytes,4,opt,name=storageCapacity"`*/
    public ж<FSGroupPolicy> FSGroupPolicy; /*`json:"fsGroupPolicy,omitempty" protobuf:"bytes,5,opt,name=fsGroupPolicy"`*/
    public slice<TokenRequest> TokenRequests; /*`json:"tokenRequests,omitempty" protobuf:"bytes,6,opt,name=tokenRequests"`*/
    public ж<bool> RequiresRepublish; /*`json:"requiresRepublish,omitempty" protobuf:"varint,7,opt,name=requiresRepublish"`*/
    public ж<bool> SELinuxMount; /*`json:"seLinuxMount,omitempty" protobuf:"varint,8,opt,name=seLinuxMount"`*/
    public ж<int64> NodeAllocatableUpdatePeriodSeconds; /*`json:"nodeAllocatableUpdatePeriodSeconds,omitempty" protobuf:"varint,9,opt,name=nodeAllocatableUpdatePeriodSeconds"`*/
    public ж<bool> ServiceAccountTokenInSecrets; /*`json:"serviceAccountTokenInSecrets,omitempty" protobuf:"varint,10,opt,name=serviceAccountTokenInSecrets"`*/
    public ж<bool> PreventPodSchedulingIfMissing; /*`json:"preventPodSchedulingIfMissing,omitempty" protobuf:"varint,11,opt,name=preventPodSchedulingIfMissing"`*/
}

partial struct FSGroupPolicy /*@string*/;

public static readonly FSGroupPolicy ReadWriteOnceWithFSTypeFSGroupPolicy = "ReadWriteOnceWithFSType"u8;
public static readonly FSGroupPolicy FileFSGroupPolicy = "File"u8;
public static readonly FSGroupPolicy NoneFSGroupPolicy = "None"u8;

partial struct VolumeLifecycleMode /*@string*/;

partial struct TokenRequest {
    public @string Audience; /*`json:"audience" protobuf:"bytes,1,opt,name=audience"`*/
    public ж<int64> ExpirationSeconds; /*`json:"expirationSeconds,omitempty" protobuf:"varint,2,opt,name=expirationSeconds"`*/
}

public static readonly VolumeLifecycleMode VolumeLifecyclePersistent = "Persistent"u8;
public static readonly VolumeLifecycleMode VolumeLifecycleEphemeral = "Ephemeral"u8;

partial struct CSINode {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CSINodeSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public CSINodeStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct CSINodeSpec {
    public slice<CSINodeDriver> Drivers; /*`json:"drivers" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,1,rep,name=drivers"`*/
}

partial struct CSINodeDriver {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string NodeID; /*`json:"nodeID" protobuf:"bytes,2,opt,name=nodeID"`*/
    public slice<@string> TopologyKeys; /*`json:"topologyKeys" protobuf:"bytes,3,rep,name=topologyKeys"`*/
    public ж<VolumeNodeResources> Allocatable; /*`json:"allocatable,omitempty" protobuf:"bytes,4,opt,name=allocatable"`*/
}

partial struct VolumeNodeResources {
    public ж<int32> Count; /*`json:"count,omitempty" protobuf:"varint,1,opt,name=count"`*/
}

partial struct StorageHealthStatusType /*@string*/;

public static readonly StorageHealthStatusType StorageUnreachable = "StorageUnreachable"u8;
public static readonly StorageHealthStatusType StorageDegraded = "StorageDegraded"u8;

partial struct StorageHealthCondition {
    public StorageHealthStatusType Status; /*`json:"status" protobuf:"bytes,1,opt,name=status,casttype=StorageHealthStatusType"`*/
    public @string Reason; /*`json:"reason" protobuf:"bytes,2,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public ж<v1.PersistentVolumeAccessMode> AccessMode; /*`json:"accessMode,omitempty" protobuf:"bytes,4,opt,name=accessMode,casttype=k8s.io/api/core/v1.PersistentVolumeAccessMode"`*/
    public ж<v1.PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty" protobuf:"bytes,5,opt,name=volumeMode,casttype=k8s.io/api/core/v1.PersistentVolumeMode"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,6,opt,name=lastTransitionTime"`*/
}

partial struct StorageHealth {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public slice<StorageHealthCondition> HealthConditions; /*`json:"healthConditions,omitempty" protobuf:"bytes,2,rep,name=healthConditions"`*/
}

partial struct CSINodeStatus {
    public slice<StorageHealth> StorageHealth; /*`json:"storageHealth,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,1,rep,name=storageHealth"`*/
}

partial struct CSINodeList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CSINode> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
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

} // end v1beta1_package
