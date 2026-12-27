/*
Copyright 2015 The Kubernetes Authors.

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

global using ServiceInternalTrafficPolicyType = go.k8s.io.api.core.v1_package.ServiceInternalTrafficPolicy;
global using ServiceExternalTrafficPolicyType = go.k8s.io.api.core.v1_package.ServiceExternalTrafficPolicy;
global using IPFamilyPolicyType = go.k8s.io.api.core.v1_package.IPFamilyPolicy;

namespace go.k8s.io.api.core;

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using global::go.k8s.io.apimachinery.pkg.util;
using schema = global::go.k8s.io.apimachinery.pkg.runtime.schema_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

public static readonly @string NamespaceDefault = "default"u8;
public static readonly @string NamespaceAll = ""u8;
public static readonly @string NamespaceNodeLease = "kube-node-lease"u8;

partial struct Volume {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    /*embed*/ public VolumeSource VolumeSource; /*`json:"" protobuf:"bytes,2,opt,name=volumeSource"`*/
}

partial struct VolumeSource {
    public ж<HostPathVolumeSource> HostPath; /*`json:"hostPath,omitempty" protobuf:"bytes,1,opt,name=hostPath"`*/
    public ж<EmptyDirVolumeSource> EmptyDir; /*`json:"emptyDir,omitempty" protobuf:"bytes,2,opt,name=emptyDir"`*/
    public ж<GCEPersistentDiskVolumeSource> GCEPersistentDisk; /*`json:"gcePersistentDisk,omitempty" protobuf:"bytes,3,opt,name=gcePersistentDisk"`*/
    public ж<AWSElasticBlockStoreVolumeSource> AWSElasticBlockStore; /*`json:"awsElasticBlockStore,omitempty" protobuf:"bytes,4,opt,name=awsElasticBlockStore"`*/
    public ж<GitRepoVolumeSource> GitRepo; /*`json:"gitRepo,omitempty" protobuf:"bytes,5,opt,name=gitRepo"`*/
    public ж<SecretVolumeSource> Secret; /*`json:"secret,omitempty" protobuf:"bytes,6,opt,name=secret"`*/
    public ж<NFSVolumeSource> NFS; /*`json:"nfs,omitempty" protobuf:"bytes,7,opt,name=nfs"`*/
    public ж<ISCSIVolumeSource> ISCSI; /*`json:"iscsi,omitempty" protobuf:"bytes,8,opt,name=iscsi"`*/
    public ж<GlusterfsVolumeSource> Glusterfs; /*`json:"glusterfs,omitempty" protobuf:"bytes,9,opt,name=glusterfs"`*/
    public ж<PersistentVolumeClaimVolumeSource> PersistentVolumeClaim; /*`json:"persistentVolumeClaim,omitempty" protobuf:"bytes,10,opt,name=persistentVolumeClaim"`*/
    public ж<RBDVolumeSource> RBD; /*`json:"rbd,omitempty" protobuf:"bytes,11,opt,name=rbd"`*/
    public ж<FlexVolumeSource> FlexVolume; /*`json:"flexVolume,omitempty" protobuf:"bytes,12,opt,name=flexVolume"`*/
    public ж<CinderVolumeSource> Cinder; /*`json:"cinder,omitempty" protobuf:"bytes,13,opt,name=cinder"`*/
    public ж<CephFSVolumeSource> CephFS; /*`json:"cephfs,omitempty" protobuf:"bytes,14,opt,name=cephfs"`*/
    public ж<FlockerVolumeSource> Flocker; /*`json:"flocker,omitempty" protobuf:"bytes,15,opt,name=flocker"`*/
    public ж<DownwardAPIVolumeSource> DownwardAPI; /*`json:"downwardAPI,omitempty" protobuf:"bytes,16,opt,name=downwardAPI"`*/
    public ж<FCVolumeSource> FC; /*`json:"fc,omitempty" protobuf:"bytes,17,opt,name=fc"`*/
    public ж<AzureFileVolumeSource> AzureFile; /*`json:"azureFile,omitempty" protobuf:"bytes,18,opt,name=azureFile"`*/
    public ж<ConfigMapVolumeSource> ConfigMap; /*`json:"configMap,omitempty" protobuf:"bytes,19,opt,name=configMap"`*/
    public ж<VsphereVirtualDiskVolumeSource> VsphereVolume; /*`json:"vsphereVolume,omitempty" protobuf:"bytes,20,opt,name=vsphereVolume"`*/
    public ж<QuobyteVolumeSource> Quobyte; /*`json:"quobyte,omitempty" protobuf:"bytes,21,opt,name=quobyte"`*/
    public ж<AzureDiskVolumeSource> AzureDisk; /*`json:"azureDisk,omitempty" protobuf:"bytes,22,opt,name=azureDisk"`*/
    public ж<PhotonPersistentDiskVolumeSource> PhotonPersistentDisk; /*`json:"photonPersistentDisk,omitempty" protobuf:"bytes,23,opt,name=photonPersistentDisk"`*/
    public ж<ProjectedVolumeSource> Projected; /*`json:"projected,omitempty" protobuf:"bytes,26,opt,name=projected"`*/
    public ж<PortworxVolumeSource> PortworxVolume; /*`json:"portworxVolume,omitempty" protobuf:"bytes,24,opt,name=portworxVolume"`*/
    public ж<ScaleIOVolumeSource> ScaleIO; /*`json:"scaleIO,omitempty" protobuf:"bytes,25,opt,name=scaleIO"`*/
    public ж<StorageOSVolumeSource> StorageOS; /*`json:"storageos,omitempty" protobuf:"bytes,27,opt,name=storageos"`*/
    public ж<CSIVolumeSource> CSI; /*`json:"csi,omitempty" protobuf:"bytes,28,opt,name=csi"`*/
    public ж<EphemeralVolumeSource> Ephemeral; /*`json:"ephemeral,omitempty" protobuf:"bytes,29,opt,name=ephemeral"`*/
    public ж<ImageVolumeSource> Image; /*`json:"image,omitempty" protobuf:"bytes,30,opt,name=image"`*/
}

partial struct PersistentVolumeClaimVolumeSource {
    public @string ClaimName; /*`json:"claimName" protobuf:"bytes,1,opt,name=claimName"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,2,opt,name=readOnly"`*/
}

partial struct PersistentVolumeSource {
    public ж<GCEPersistentDiskVolumeSource> GCEPersistentDisk; /*`json:"gcePersistentDisk,omitempty" protobuf:"bytes,1,opt,name=gcePersistentDisk"`*/
    public ж<AWSElasticBlockStoreVolumeSource> AWSElasticBlockStore; /*`json:"awsElasticBlockStore,omitempty" protobuf:"bytes,2,opt,name=awsElasticBlockStore"`*/
    public ж<HostPathVolumeSource> HostPath; /*`json:"hostPath,omitempty" protobuf:"bytes,3,opt,name=hostPath"`*/
    public ж<GlusterfsPersistentVolumeSource> Glusterfs; /*`json:"glusterfs,omitempty" protobuf:"bytes,4,opt,name=glusterfs"`*/
    public ж<NFSVolumeSource> NFS; /*`json:"nfs,omitempty" protobuf:"bytes,5,opt,name=nfs"`*/
    public ж<RBDPersistentVolumeSource> RBD; /*`json:"rbd,omitempty" protobuf:"bytes,6,opt,name=rbd"`*/
    public ж<ISCSIPersistentVolumeSource> ISCSI; /*`json:"iscsi,omitempty" protobuf:"bytes,7,opt,name=iscsi"`*/
    public ж<CinderPersistentVolumeSource> Cinder; /*`json:"cinder,omitempty" protobuf:"bytes,8,opt,name=cinder"`*/
    public ж<CephFSPersistentVolumeSource> CephFS; /*`json:"cephfs,omitempty" protobuf:"bytes,9,opt,name=cephfs"`*/
    public ж<FCVolumeSource> FC; /*`json:"fc,omitempty" protobuf:"bytes,10,opt,name=fc"`*/
    public ж<FlockerVolumeSource> Flocker; /*`json:"flocker,omitempty" protobuf:"bytes,11,opt,name=flocker"`*/
    public ж<FlexPersistentVolumeSource> FlexVolume; /*`json:"flexVolume,omitempty" protobuf:"bytes,12,opt,name=flexVolume"`*/
    public ж<AzureFilePersistentVolumeSource> AzureFile; /*`json:"azureFile,omitempty" protobuf:"bytes,13,opt,name=azureFile"`*/
    public ж<VsphereVirtualDiskVolumeSource> VsphereVolume; /*`json:"vsphereVolume,omitempty" protobuf:"bytes,14,opt,name=vsphereVolume"`*/
    public ж<QuobyteVolumeSource> Quobyte; /*`json:"quobyte,omitempty" protobuf:"bytes,15,opt,name=quobyte"`*/
    public ж<AzureDiskVolumeSource> AzureDisk; /*`json:"azureDisk,omitempty" protobuf:"bytes,16,opt,name=azureDisk"`*/
    public ж<PhotonPersistentDiskVolumeSource> PhotonPersistentDisk; /*`json:"photonPersistentDisk,omitempty" protobuf:"bytes,17,opt,name=photonPersistentDisk"`*/
    public ж<PortworxVolumeSource> PortworxVolume; /*`json:"portworxVolume,omitempty" protobuf:"bytes,18,opt,name=portworxVolume"`*/
    public ж<ScaleIOPersistentVolumeSource> ScaleIO; /*`json:"scaleIO,omitempty" protobuf:"bytes,19,opt,name=scaleIO"`*/
    public ж<LocalVolumeSource> Local; /*`json:"local,omitempty" protobuf:"bytes,20,opt,name=local"`*/
    public ж<StorageOSPersistentVolumeSource> StorageOS; /*`json:"storageos,omitempty" protobuf:"bytes,21,opt,name=storageos"`*/
    public ж<CSIPersistentVolumeSource> CSI; /*`json:"csi,omitempty" protobuf:"bytes,22,opt,name=csi"`*/
}

public static readonly @string BetaStorageClassAnnotation = "volume.beta.kubernetes.io/storage-class"u8;
public static readonly @string MountOptionAnnotation = "volume.beta.kubernetes.io/mount-options"u8;

partial struct PersistentVolume {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PersistentVolumeSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public PersistentVolumeStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PersistentVolumeSpec {
    public ResourceList Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,1,rep,name=capacity,casttype=ResourceList,castkey=ResourceName"`*/
    /*embed*/ public PersistentVolumeSource PersistentVolumeSource; /*`json:"" protobuf:"bytes,2,opt,name=persistentVolumeSource"`*/
    public slice<PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty" protobuf:"bytes,3,rep,name=accessModes,casttype=PersistentVolumeAccessMode"`*/
    public ж<ObjectReference> ClaimRef; /*`json:"claimRef,omitempty" protobuf:"bytes,4,opt,name=claimRef"`*/
    public PersistentVolumeReclaimPolicy PersistentVolumeReclaimPolicy; /*`json:"persistentVolumeReclaimPolicy,omitempty" protobuf:"bytes,5,opt,name=persistentVolumeReclaimPolicy,casttype=PersistentVolumeReclaimPolicy"`*/
    public @string StorageClassName; /*`json:"storageClassName,omitempty" protobuf:"bytes,6,opt,name=storageClassName"`*/
    public slice<@string> MountOptions; /*`json:"mountOptions,omitempty" protobuf:"bytes,7,opt,name=mountOptions"`*/
    public ж<PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty" protobuf:"bytes,8,opt,name=volumeMode,casttype=PersistentVolumeMode"`*/
    public ж<VolumeNodeAffinity> NodeAffinity; /*`json:"nodeAffinity,omitempty" protobuf:"bytes,9,opt,name=nodeAffinity"`*/
    public ж<@string> VolumeAttributesClassName; /*`json:"volumeAttributesClassName,omitempty" protobuf:"bytes,10,opt,name=volumeAttributesClassName"`*/
}

partial struct VolumeNodeAffinity {
    public ж<NodeSelector> Required; /*`json:"required,omitempty" protobuf:"bytes,1,opt,name=required"`*/
}

partial struct PersistentVolumeReclaimPolicy /*@string*/;

public static readonly PersistentVolumeReclaimPolicy PersistentVolumeReclaimRecycle = "Recycle"u8;
public static readonly PersistentVolumeReclaimPolicy PersistentVolumeReclaimDelete = "Delete"u8;
public static readonly PersistentVolumeReclaimPolicy PersistentVolumeReclaimRetain = "Retain"u8;

partial struct PersistentVolumeMode /*@string*/;

public static readonly PersistentVolumeMode PersistentVolumeBlock = "Block"u8;
public static readonly PersistentVolumeMode PersistentVolumeFilesystem = "Filesystem"u8;

partial struct PersistentVolumeStatus {
    public PersistentVolumePhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,1,opt,name=phase,casttype=PersistentVolumePhase"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,2,opt,name=message"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,3,opt,name=reason"`*/
    public ж<metav1.Time> LastPhaseTransitionTime; /*`json:"lastPhaseTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastPhaseTransitionTime"`*/
}

partial struct PersistentVolumeList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PersistentVolume> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PersistentVolumeClaim {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PersistentVolumeClaimSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public PersistentVolumeClaimStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PersistentVolumeClaimList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PersistentVolumeClaim> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PersistentVolumeClaimSpec {
    public slice<PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty" protobuf:"bytes,1,rep,name=accessModes,casttype=PersistentVolumeAccessMode"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,4,opt,name=selector"`*/
    public VolumeResourceRequirements Resources; /*`json:"resources,omitempty" protobuf:"bytes,2,opt,name=resources"`*/
    public @string VolumeName; /*`json:"volumeName,omitempty" protobuf:"bytes,3,opt,name=volumeName"`*/
    public ж<@string> StorageClassName; /*`json:"storageClassName,omitempty" protobuf:"bytes,5,opt,name=storageClassName"`*/
    public ж<PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty" protobuf:"bytes,6,opt,name=volumeMode,casttype=PersistentVolumeMode"`*/
    public ж<TypedLocalObjectReference> DataSource; /*`json:"dataSource,omitempty" protobuf:"bytes,7,opt,name=dataSource"`*/
    public ж<TypedObjectReference> DataSourceRef; /*`json:"dataSourceRef,omitempty" protobuf:"bytes,8,opt,name=dataSourceRef"`*/
    public ж<@string> VolumeAttributesClassName; /*`json:"volumeAttributesClassName,omitempty" protobuf:"bytes,9,opt,name=volumeAttributesClassName"`*/
}

partial struct TypedObjectReference {
    public ж<@string> APIGroup; /*`json:"apiGroup" protobuf:"bytes,1,opt,name=apiGroup"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
    public ж<@string> Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,4,opt,name=namespace"`*/
}

partial struct PersistentVolumeClaimConditionType /*@string*/;

public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimResizing = "Resizing"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimFileSystemResizePending = "FileSystemResizePending"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimControllerResizeError = "ControllerResizeError"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimNodeResizeError = "NodeResizeError"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimVolumeModifyVolumeError = "ModifyVolumeError"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimVolumeModifyingVolume = "ModifyingVolume"u8;
public static readonly PersistentVolumeClaimConditionType PersistentVolumeClaimUnused = "Unused"u8;

partial struct ClaimResourceStatus /*@string*/;

public static readonly ClaimResourceStatus PersistentVolumeClaimControllerResizeInProgress = "ControllerResizeInProgress"u8;
public static readonly ClaimResourceStatus PersistentVolumeClaimControllerResizeInfeasible = "ControllerResizeInfeasible"u8;
public static readonly ClaimResourceStatus PersistentVolumeClaimNodeResizePending = "NodeResizePending"u8;
public static readonly ClaimResourceStatus PersistentVolumeClaimNodeResizeInProgress = "NodeResizeInProgress"u8;
public static readonly ClaimResourceStatus PersistentVolumeClaimNodeResizeInfeasible = "NodeResizeInfeasible"u8;

partial struct PersistentVolumeClaimModifyVolumeStatus /*@string*/;

public static readonly PersistentVolumeClaimModifyVolumeStatus PersistentVolumeClaimModifyVolumePending = "Pending"u8;
public static readonly PersistentVolumeClaimModifyVolumeStatus PersistentVolumeClaimModifyVolumeInProgress = "InProgress"u8;
public static readonly PersistentVolumeClaimModifyVolumeStatus PersistentVolumeClaimModifyVolumeInfeasible = "Infeasible"u8;

partial struct ModifyVolumeStatus {
    public @string TargetVolumeAttributesClassName; /*`json:"targetVolumeAttributesClassName,omitempty" protobuf:"bytes,1,opt,name=targetVolumeAttributesClassName"`*/
    public PersistentVolumeClaimModifyVolumeStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=PersistentVolumeClaimModifyVolumeStatus"`*/
}

partial struct PersistentVolumeClaimCondition {
    public PersistentVolumeClaimConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=PersistentVolumeClaimConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastProbeTime; /*`json:"lastProbeTime,omitempty" protobuf:"bytes,3,opt,name=lastProbeTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct VolumeHealthStatusType /*@string*/;

public static readonly VolumeHealthStatusType VolumeHealthInaccessible = "Inaccessible"u8;
public static readonly VolumeHealthStatusType VolumeHealthDataLoss = "DataLoss"u8;
public static readonly VolumeHealthStatusType VolumeHealthDegraded = "Degraded"u8;

partial struct VolumeHealthCondition {
    public VolumeHealthStatusType Status; /*`json:"status" protobuf:"bytes,1,opt,name=status,casttype=VolumeHealthStatusType"`*/
    public @string Reason; /*`json:"reason" protobuf:"bytes,2,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
}

partial struct VolumeHealthStatus {
    public slice<VolumeHealthCondition> HealthConditions; /*`json:"healthConditions,omitempty" patchStrategy:"merge" patchMergeKey:"status" protobuf:"bytes,1,rep,name=healthConditions"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,2,opt,name=lastTransitionTime"`*/
}

partial struct PodVolumeHealth {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public slice<VolumeHealthCondition> HealthConditions; /*`json:"healthConditions,omitempty" patchStrategy:"merge" patchMergeKey:"status" protobuf:"bytes,2,rep,name=healthConditions"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
}

partial struct PersistentVolumeClaimStatus {
    public PersistentVolumeClaimPhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,1,opt,name=phase,casttype=PersistentVolumeClaimPhase"`*/
    public slice<PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty" protobuf:"bytes,2,rep,name=accessModes,casttype=PersistentVolumeAccessMode"`*/
    public ResourceList Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,3,rep,name=capacity,casttype=ResourceList,castkey=ResourceName"`*/
    public slice<PersistentVolumeClaimCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,4,rep,name=conditions"`*/
    public ResourceList AllocatedResources; /*`json:"allocatedResources,omitempty" protobuf:"bytes,5,rep,name=allocatedResources,casttype=ResourceList,castkey=ResourceName"`*/
    public map<ResourceName, ClaimResourceStatus> AllocatedResourceStatuses; /*`json:"allocatedResourceStatuses,omitempty" protobuf:"bytes,7,rep,name=allocatedResourceStatuses"`*/
    public ж<@string> CurrentVolumeAttributesClassName; /*`json:"currentVolumeAttributesClassName,omitempty" protobuf:"bytes,8,opt,name=currentVolumeAttributesClassName"`*/
    public ж<ModifyVolumeStatus> ModifyVolumeStatus; /*`json:"modifyVolumeStatus,omitempty" protobuf:"bytes,9,opt,name=modifyVolumeStatus"`*/
    public ж<VolumeHealthStatus> HealthStatus; /*`json:"healthStatus,omitempty" protobuf:"bytes,10,opt,name=healthStatus"`*/
}

partial struct PersistentVolumeAccessMode /*@string*/;

public static readonly PersistentVolumeAccessMode ReadWriteOnce = "ReadWriteOnce"u8;
public static readonly PersistentVolumeAccessMode ReadOnlyMany = "ReadOnlyMany"u8;
public static readonly PersistentVolumeAccessMode ReadWriteMany = "ReadWriteMany"u8;
public static readonly PersistentVolumeAccessMode ReadWriteOncePod = "ReadWriteOncePod"u8;

partial struct PersistentVolumePhase /*@string*/;

public static readonly PersistentVolumePhase VolumePending = "Pending"u8;
public static readonly PersistentVolumePhase VolumeAvailable = "Available"u8;
public static readonly PersistentVolumePhase VolumeBound = "Bound"u8;
public static readonly PersistentVolumePhase VolumeReleased = "Released"u8;
public static readonly PersistentVolumePhase VolumeFailed = "Failed"u8;

partial struct PersistentVolumeClaimPhase /*@string*/;

public static readonly PersistentVolumeClaimPhase ClaimPending = "Pending"u8;
public static readonly PersistentVolumeClaimPhase ClaimBound = "Bound"u8;
public static readonly PersistentVolumeClaimPhase ClaimLost = "Lost"u8;

partial struct HostPathType /*@string*/;

public static readonly HostPathType HostPathUnset = ""u8;
public static readonly HostPathType HostPathDirectoryOrCreate = "DirectoryOrCreate"u8;
public static readonly HostPathType HostPathDirectory = "Directory"u8;
public static readonly HostPathType HostPathFileOrCreate = "FileOrCreate"u8;
public static readonly HostPathType HostPathFile = "File"u8;
public static readonly HostPathType HostPathSocket = "Socket"u8;
public static readonly HostPathType HostPathCharDev = "CharDevice"u8;
public static readonly HostPathType HostPathBlockDev = "BlockDevice"u8;

partial struct HostPathVolumeSource {
    public @string Path; /*`json:"path" protobuf:"bytes,1,opt,name=path"`*/
    public ж<HostPathType> Type; /*`json:"type,omitempty" protobuf:"bytes,2,opt,name=type"`*/
}

partial struct EmptyDirVolumeSource {
    public StorageMedium Medium; /*`json:"medium,omitempty" protobuf:"bytes,1,opt,name=medium,casttype=StorageMedium"`*/
    public ж<resource.Quantity> SizeLimit; /*`json:"sizeLimit,omitempty" protobuf:"bytes,2,opt,name=sizeLimit"`*/
    public ж<int32> Mode; /*`json:"mode,omitempty" protobuf:"varint,3,opt,name=mode"`*/
}

partial struct GlusterfsVolumeSource {
    public @string EndpointsName; /*`json:"endpoints" protobuf:"bytes,1,opt,name=endpoints"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,2,opt,name=path"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
}

partial struct GlusterfsPersistentVolumeSource {
    public @string EndpointsName; /*`json:"endpoints" protobuf:"bytes,1,opt,name=endpoints"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,2,opt,name=path"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public ж<@string> EndpointsNamespace; /*`json:"endpointsNamespace,omitempty" protobuf:"bytes,4,opt,name=endpointsNamespace"`*/
}

partial struct RBDVolumeSource {
    public slice<@string> CephMonitors; /*`json:"monitors" protobuf:"bytes,1,rep,name=monitors"`*/
    public @string RBDImage; /*`json:"image" protobuf:"bytes,2,opt,name=image"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public @string RBDPool; /*`json:"pool,omitempty" protobuf:"bytes,4,opt,name=pool"`*/
    public @string RadosUser; /*`json:"user,omitempty" protobuf:"bytes,5,opt,name=user"`*/
    public @string Keyring; /*`json:"keyring,omitempty" protobuf:"bytes,6,opt,name=keyring"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,7,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,8,opt,name=readOnly"`*/
}

partial struct RBDPersistentVolumeSource {
    public slice<@string> CephMonitors; /*`json:"monitors" protobuf:"bytes,1,rep,name=monitors"`*/
    public @string RBDImage; /*`json:"image" protobuf:"bytes,2,opt,name=image"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public @string RBDPool; /*`json:"pool,omitempty" protobuf:"bytes,4,opt,name=pool"`*/
    public @string RadosUser; /*`json:"user,omitempty" protobuf:"bytes,5,opt,name=user"`*/
    public @string Keyring; /*`json:"keyring,omitempty" protobuf:"bytes,6,opt,name=keyring"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,7,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,8,opt,name=readOnly"`*/
}

partial struct CinderVolumeSource {
    public @string VolumeID; /*`json:"volumeID" protobuf:"bytes,1,opt,name=volumeID"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,4,opt,name=secretRef"`*/
}

partial struct CinderPersistentVolumeSource {
    public @string VolumeID; /*`json:"volumeID" protobuf:"bytes,1,opt,name=volumeID"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,4,opt,name=secretRef"`*/
}

partial struct CephFSVolumeSource {
    public slice<@string> Monitors; /*`json:"monitors" protobuf:"bytes,1,rep,name=monitors"`*/
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,2,opt,name=path"`*/
    public @string User; /*`json:"user,omitempty" protobuf:"bytes,3,opt,name=user"`*/
    public @string SecretFile; /*`json:"secretFile,omitempty" protobuf:"bytes,4,opt,name=secretFile"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,5,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,6,opt,name=readOnly"`*/
}

partial struct SecretReference {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,2,opt,name=namespace"`*/
}

partial struct CephFSPersistentVolumeSource {
    public slice<@string> Monitors; /*`json:"monitors" protobuf:"bytes,1,rep,name=monitors"`*/
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,2,opt,name=path"`*/
    public @string User; /*`json:"user,omitempty" protobuf:"bytes,3,opt,name=user"`*/
    public @string SecretFile; /*`json:"secretFile,omitempty" protobuf:"bytes,4,opt,name=secretFile"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,5,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,6,opt,name=readOnly"`*/
}

partial struct FlockerVolumeSource {
    public @string DatasetName; /*`json:"datasetName,omitempty" protobuf:"bytes,1,opt,name=datasetName"`*/
    public @string DatasetUUID; /*`json:"datasetUUID,omitempty" protobuf:"bytes,2,opt,name=datasetUUID"`*/
}

partial struct StorageMedium /*@string*/;

public static readonly StorageMedium StorageMediumDefault = ""u8;
public static readonly StorageMedium StorageMediumMemory = "Memory"u8;
public static readonly StorageMedium StorageMediumHugePages = "HugePages"u8;
public static readonly StorageMedium StorageMediumHugePagesPrefix = "HugePages-"u8;

partial struct Protocol /*@string*/;

public static readonly Protocol ProtocolTCP = "TCP"u8;
public static readonly Protocol ProtocolUDP = "UDP"u8;
public static readonly Protocol ProtocolSCTP = "SCTP"u8;

partial struct GCEPersistentDiskVolumeSource {
    public @string PDName; /*`json:"pdName" protobuf:"bytes,1,opt,name=pdName"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public int32 Partition; /*`json:"partition,omitempty" protobuf:"varint,3,opt,name=partition"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
}

partial struct QuobyteVolumeSource {
    public @string Registry; /*`json:"registry" protobuf:"bytes,1,opt,name=registry"`*/
    public @string Volume; /*`json:"volume" protobuf:"bytes,2,opt,name=volume"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public @string User; /*`json:"user,omitempty" protobuf:"bytes,4,opt,name=user"`*/
    public @string Group; /*`json:"group,omitempty" protobuf:"bytes,5,opt,name=group"`*/
    public @string Tenant; /*`json:"tenant,omitempty" protobuf:"bytes,6,opt,name=tenant"`*/
}

partial struct FlexPersistentVolumeSource {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,opt,name=driver"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,3,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
    public map<@string, @string> Options; /*`json:"options,omitempty" protobuf:"bytes,5,rep,name=options"`*/
}

partial struct FlexVolumeSource {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,opt,name=driver"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,3,opt,name=secretRef"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
    public map<@string, @string> Options; /*`json:"options,omitempty" protobuf:"bytes,5,rep,name=options"`*/
}

partial struct AWSElasticBlockStoreVolumeSource {
    public @string VolumeID; /*`json:"volumeID" protobuf:"bytes,1,opt,name=volumeID"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public int32 Partition; /*`json:"partition,omitempty" protobuf:"varint,3,opt,name=partition"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
}

partial struct GitRepoVolumeSource {
    public @string Repository; /*`json:"repository" protobuf:"bytes,1,opt,name=repository"`*/
    public @string Revision; /*`json:"revision,omitempty" protobuf:"bytes,2,opt,name=revision"`*/
    public @string Directory; /*`json:"directory,omitempty" protobuf:"bytes,3,opt,name=directory"`*/
}

partial struct SecretVolumeSource {
    public @string SecretName; /*`json:"secretName,omitempty" protobuf:"bytes,1,opt,name=secretName"`*/
    public slice<KeyToPath> Items; /*`json:"items,omitempty" protobuf:"bytes,2,rep,name=items"`*/
    public ж<int32> DefaultMode; /*`json:"defaultMode,omitempty" protobuf:"bytes,3,opt,name=defaultMode"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,4,opt,name=optional"`*/
    public ж<int64> DefaultUser; /*`json:"defaultUser,omitempty" protobuf:"varint,5,opt,name=defaultUser"`*/
}

public const int32 SecretVolumeSourceDefaultMode = /* 0644 */ 420;

partial struct SecretProjection {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public slice<KeyToPath> Items; /*`json:"items,omitempty" protobuf:"bytes,2,rep,name=items"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,4,opt,name=optional"`*/
}

partial struct NFSVolumeSource {
    public @string Server; /*`json:"server" protobuf:"bytes,1,opt,name=server"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,2,opt,name=path"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
}

partial struct ISCSIVolumeSource {
    public @string TargetPortal; /*`json:"targetPortal" protobuf:"bytes,1,opt,name=targetPortal"`*/
    public @string IQN; /*`json:"iqn" protobuf:"bytes,2,opt,name=iqn"`*/
    public int32 Lun; /*`json:"lun" protobuf:"varint,3,opt,name=lun"`*/
    public @string ISCSIInterface; /*`json:"iscsiInterface,omitempty" protobuf:"bytes,4,opt,name=iscsiInterface"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,5,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,6,opt,name=readOnly"`*/
    public slice<@string> Portals; /*`json:"portals,omitempty" protobuf:"bytes,7,opt,name=portals"`*/
    public bool DiscoveryCHAPAuth; /*`json:"chapAuthDiscovery,omitempty" protobuf:"varint,8,opt,name=chapAuthDiscovery"`*/
    public bool SessionCHAPAuth; /*`json:"chapAuthSession,omitempty" protobuf:"varint,11,opt,name=chapAuthSession"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,10,opt,name=secretRef"`*/
    public ж<@string> InitiatorName; /*`json:"initiatorName,omitempty" protobuf:"bytes,12,opt,name=initiatorName"`*/
}

partial struct ISCSIPersistentVolumeSource {
    public @string TargetPortal; /*`json:"targetPortal" protobuf:"bytes,1,opt,name=targetPortal"`*/
    public @string IQN; /*`json:"iqn" protobuf:"bytes,2,opt,name=iqn"`*/
    public int32 Lun; /*`json:"lun" protobuf:"varint,3,opt,name=lun"`*/
    public @string ISCSIInterface; /*`json:"iscsiInterface,omitempty" protobuf:"bytes,4,opt,name=iscsiInterface"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,5,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,6,opt,name=readOnly"`*/
    public slice<@string> Portals; /*`json:"portals,omitempty" protobuf:"bytes,7,opt,name=portals"`*/
    public bool DiscoveryCHAPAuth; /*`json:"chapAuthDiscovery,omitempty" protobuf:"varint,8,opt,name=chapAuthDiscovery"`*/
    public bool SessionCHAPAuth; /*`json:"chapAuthSession,omitempty" protobuf:"varint,11,opt,name=chapAuthSession"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,10,opt,name=secretRef"`*/
    public ж<@string> InitiatorName; /*`json:"initiatorName,omitempty" protobuf:"bytes,12,opt,name=initiatorName"`*/
}

partial struct FCVolumeSource {
    public slice<@string> TargetWWNs; /*`json:"targetWWNs,omitempty" protobuf:"bytes,1,rep,name=targetWWNs"`*/
    public ж<int32> Lun; /*`json:"lun,omitempty" protobuf:"varint,2,opt,name=lun"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
    public slice<@string> WWIDs; /*`json:"wwids,omitempty" protobuf:"bytes,5,rep,name=wwids"`*/
}

partial struct AzureFileVolumeSource {
    public @string SecretName; /*`json:"secretName" protobuf:"bytes,1,opt,name=secretName"`*/
    public @string ShareName; /*`json:"shareName" protobuf:"bytes,2,opt,name=shareName"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
}

partial struct AzureFilePersistentVolumeSource {
    public @string SecretName; /*`json:"secretName" protobuf:"bytes,1,opt,name=secretName"`*/
    public @string ShareName; /*`json:"shareName" protobuf:"bytes,2,opt,name=shareName"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public ж<@string> SecretNamespace; /*`json:"secretNamespace" protobuf:"bytes,4,opt,name=secretNamespace"`*/
}

partial struct VsphereVirtualDiskVolumeSource {
    public @string VolumePath; /*`json:"volumePath" protobuf:"bytes,1,opt,name=volumePath"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public @string StoragePolicyName; /*`json:"storagePolicyName,omitempty" protobuf:"bytes,3,opt,name=storagePolicyName"`*/
    public @string StoragePolicyID; /*`json:"storagePolicyID,omitempty" protobuf:"bytes,4,opt,name=storagePolicyID"`*/
}

partial struct PhotonPersistentDiskVolumeSource {
    public @string PdID; /*`json:"pdID" protobuf:"bytes,1,opt,name=pdID"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
}

partial struct AzureDataDiskCachingMode /*@string*/;

partial struct AzureDataDiskKind /*@string*/;

public static readonly AzureDataDiskCachingMode AzureDataDiskCachingNone = "None"u8;
public static readonly AzureDataDiskCachingMode AzureDataDiskCachingReadOnly = "ReadOnly"u8;
public static readonly AzureDataDiskCachingMode AzureDataDiskCachingReadWrite = "ReadWrite"u8;
public static readonly AzureDataDiskKind AzureSharedBlobDisk = "Shared"u8;
public static readonly AzureDataDiskKind AzureDedicatedBlobDisk = "Dedicated"u8;
public static readonly AzureDataDiskKind AzureManagedDisk = "Managed"u8;

partial struct AzureDiskVolumeSource {
    public @string DiskName; /*`json:"diskName" protobuf:"bytes,1,opt,name=diskName"`*/
    public @string DataDiskURI; /*`json:"diskURI" protobuf:"bytes,2,opt,name=diskURI"`*/
    public ж<AzureDataDiskCachingMode> CachingMode; /*`json:"cachingMode,omitempty" protobuf:"bytes,3,opt,name=cachingMode,casttype=AzureDataDiskCachingMode"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty" protobuf:"bytes,4,opt,name=fsType"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,5,opt,name=readOnly"`*/
    public ж<AzureDataDiskKind> Kind; /*`json:"kind,omitempty" protobuf:"bytes,6,opt,name=kind,casttype=AzureDataDiskKind"`*/
}

partial struct PortworxVolumeSource {
    public @string VolumeID; /*`json:"volumeID" protobuf:"bytes,1,opt,name=volumeID"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
}

partial struct ScaleIOVolumeSource {
    public @string Gateway; /*`json:"gateway" protobuf:"bytes,1,opt,name=gateway"`*/
    public @string System; /*`json:"system" protobuf:"bytes,2,opt,name=system"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef" protobuf:"bytes,3,opt,name=secretRef"`*/
    public bool SSLEnabled; /*`json:"sslEnabled,omitempty" protobuf:"varint,4,opt,name=sslEnabled"`*/
    public @string ProtectionDomain; /*`json:"protectionDomain,omitempty" protobuf:"bytes,5,opt,name=protectionDomain"`*/
    public @string StoragePool; /*`json:"storagePool,omitempty" protobuf:"bytes,6,opt,name=storagePool"`*/
    public @string StorageMode; /*`json:"storageMode,omitempty" protobuf:"bytes,7,opt,name=storageMode"`*/
    public @string VolumeName; /*`json:"volumeName,omitempty" protobuf:"bytes,8,opt,name=volumeName"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,9,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,10,opt,name=readOnly"`*/
}

partial struct ScaleIOPersistentVolumeSource {
    public @string Gateway; /*`json:"gateway" protobuf:"bytes,1,opt,name=gateway"`*/
    public @string System; /*`json:"system" protobuf:"bytes,2,opt,name=system"`*/
    public ж<SecretReference> SecretRef; /*`json:"secretRef" protobuf:"bytes,3,opt,name=secretRef"`*/
    public bool SSLEnabled; /*`json:"sslEnabled,omitempty" protobuf:"varint,4,opt,name=sslEnabled"`*/
    public @string ProtectionDomain; /*`json:"protectionDomain,omitempty" protobuf:"bytes,5,opt,name=protectionDomain"`*/
    public @string StoragePool; /*`json:"storagePool,omitempty" protobuf:"bytes,6,opt,name=storagePool"`*/
    public @string StorageMode; /*`json:"storageMode,omitempty" protobuf:"bytes,7,opt,name=storageMode"`*/
    public @string VolumeName; /*`json:"volumeName,omitempty" protobuf:"bytes,8,opt,name=volumeName"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,9,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,10,opt,name=readOnly"`*/
}

partial struct StorageOSVolumeSource {
    public @string VolumeName; /*`json:"volumeName,omitempty" protobuf:"bytes,1,opt,name=volumeName"`*/
    public @string VolumeNamespace; /*`json:"volumeNamespace,omitempty" protobuf:"bytes,2,opt,name=volumeNamespace"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
    public ж<LocalObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,5,opt,name=secretRef"`*/
}

partial struct StorageOSPersistentVolumeSource {
    public @string VolumeName; /*`json:"volumeName,omitempty" protobuf:"bytes,1,opt,name=volumeName"`*/
    public @string VolumeNamespace; /*`json:"volumeNamespace,omitempty" protobuf:"bytes,2,opt,name=volumeNamespace"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,4,opt,name=readOnly"`*/
    public ж<ObjectReference> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,5,opt,name=secretRef"`*/
}

partial struct ConfigMapVolumeSource {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public slice<KeyToPath> Items; /*`json:"items,omitempty" protobuf:"bytes,2,rep,name=items"`*/
    public ж<int32> DefaultMode; /*`json:"defaultMode,omitempty" protobuf:"varint,3,opt,name=defaultMode"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,4,opt,name=optional"`*/
    public ж<int64> DefaultUser; /*`json:"defaultUser,omitempty" protobuf:"varint,5,opt,name=defaultUser"`*/
}

public const int32 ConfigMapVolumeSourceDefaultMode = /* 0644 */ 420;

partial struct ConfigMapProjection {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public slice<KeyToPath> Items; /*`json:"items,omitempty" protobuf:"bytes,2,rep,name=items"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,4,opt,name=optional"`*/
}

partial struct ServiceAccountTokenProjection {
    public @string Audience; /*`json:"audience,omitempty" protobuf:"bytes,1,rep,name=audience"`*/
    public ж<int64> ExpirationSeconds; /*`json:"expirationSeconds,omitempty" protobuf:"varint,2,opt,name=expirationSeconds"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,3,opt,name=path"`*/
    public ж<int64> User; /*`json:"user,omitempty" protobuf:"varint,4,opt,name=user"`*/
}

partial struct ClusterTrustBundleProjection {
    public ж<@string> Name; /*`json:"name,omitempty" protobuf:"bytes,1,rep,name=name"`*/
    public ж<@string> SignerName; /*`json:"signerName,omitempty" protobuf:"bytes,2,rep,name=signerName"`*/
    public ж<metav1.LabelSelector> LabelSelector; /*`json:"labelSelector,omitempty" protobuf:"bytes,3,rep,name=labelSelector"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,5,opt,name=optional"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,4,rep,name=path"`*/
    public ж<int64> User; /*`json:"user,omitempty" protobuf:"varint,6,opt,name=user"`*/
}

partial struct PodCertificateProjection {
    public @string SignerName; /*`json:"signerName,omitempty" protobuf:"bytes,1,rep,name=signerName"`*/
    public @string KeyType; /*`json:"keyType,omitempty" protobuf:"bytes,2,rep,name=keyType"`*/
    public ж<int32> MaxExpirationSeconds; /*`json:"maxExpirationSeconds,omitempty" protobuf:"varint,3,opt,name=maxExpirationSeconds"`*/
    public @string CredentialBundlePath; /*`json:"credentialBundlePath,omitempty" protobuf:"bytes,4,rep,name=credentialBundlePath"`*/
    public @string KeyPath; /*`json:"keyPath,omitempty" protobuf:"bytes,5,rep,name=keyPath"`*/
    public @string CertificateChainPath; /*`json:"certificateChainPath,omitempty" protobuf:"bytes,6,rep,name=certificateChainPath"`*/
    public map<@string, @string> UserAnnotations; /*`json:"userAnnotations,omitempty" protobuf:"bytes,7,rep,name=userAnnotations"`*/
    public ж<int64> User; /*`json:"user,omitempty" protobuf:"varint,8,opt,name=user"`*/
}

partial struct ProjectedVolumeSource {
    public slice<VolumeProjection> Sources; /*`json:"sources" protobuf:"bytes,1,rep,name=sources"`*/
    public ж<int32> DefaultMode; /*`json:"defaultMode,omitempty" protobuf:"varint,2,opt,name=defaultMode"`*/
    public ж<int64> DefaultUser; /*`json:"defaultUser,omitempty" protobuf:"varint,3,opt,name=defaultUser"`*/
}

partial struct VolumeProjection {
    public ж<SecretProjection> Secret; /*`json:"secret,omitempty" protobuf:"bytes,1,opt,name=secret"`*/
    public ж<DownwardAPIProjection> DownwardAPI; /*`json:"downwardAPI,omitempty" protobuf:"bytes,2,opt,name=downwardAPI"`*/
    public ж<ConfigMapProjection> ConfigMap; /*`json:"configMap,omitempty" protobuf:"bytes,3,opt,name=configMap"`*/
    public ж<ServiceAccountTokenProjection> ServiceAccountToken; /*`json:"serviceAccountToken,omitempty" protobuf:"bytes,4,opt,name=serviceAccountToken"`*/
    public ж<ClusterTrustBundleProjection> ClusterTrustBundle; /*`json:"clusterTrustBundle,omitempty" protobuf:"bytes,5,opt,name=clusterTrustBundle"`*/
    public ж<PodCertificateProjection> PodCertificate; /*`json:"podCertificate,omitempty" protobuf:"bytes,6,opt,name=podCertificate"`*/
}

public const int32 ProjectedVolumeSourceDefaultMode = /* 0644 */ 420;

partial struct KeyToPath {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,2,opt,name=path"`*/
    public ж<int32> Mode; /*`json:"mode,omitempty" protobuf:"varint,3,opt,name=mode"`*/
    public ж<int64> User; /*`json:"user,omitempty" protobuf:"varint,4,opt,name=user"`*/
}

partial struct LocalVolumeSource {
    public @string Path; /*`json:"path" protobuf:"bytes,1,opt,name=path"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty" protobuf:"bytes,2,opt,name=fsType"`*/
}

partial struct CSIPersistentVolumeSource {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,opt,name=driver"`*/
    public @string VolumeHandle; /*`json:"volumeHandle" protobuf:"bytes,2,opt,name=volumeHandle"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public @string FSType; /*`json:"fsType,omitempty" protobuf:"bytes,4,opt,name=fsType"`*/
    public map<@string, @string> VolumeAttributes; /*`json:"volumeAttributes,omitempty" protobuf:"bytes,5,rep,name=volumeAttributes"`*/
    public ж<SecretReference> ControllerPublishSecretRef; /*`json:"controllerPublishSecretRef,omitempty" protobuf:"bytes,6,opt,name=controllerPublishSecretRef"`*/
    public ж<SecretReference> NodeStageSecretRef; /*`json:"nodeStageSecretRef,omitempty" protobuf:"bytes,7,opt,name=nodeStageSecretRef"`*/
    public ж<SecretReference> NodePublishSecretRef; /*`json:"nodePublishSecretRef,omitempty" protobuf:"bytes,8,opt,name=nodePublishSecretRef"`*/
    public ж<SecretReference> ControllerExpandSecretRef; /*`json:"controllerExpandSecretRef,omitempty" protobuf:"bytes,9,opt,name=controllerExpandSecretRef"`*/
    public ж<SecretReference> NodeExpandSecretRef; /*`json:"nodeExpandSecretRef,omitempty" protobuf:"bytes,10,opt,name=nodeExpandSecretRef"`*/
}

partial struct CSIVolumeSource {
    public @string Driver; /*`json:"driver" protobuf:"bytes,1,opt,name=driver"`*/
    public ж<bool> ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,2,opt,name=readOnly"`*/
    public ж<@string> FSType; /*`json:"fsType,omitempty" protobuf:"bytes,3,opt,name=fsType"`*/
    public map<@string, @string> VolumeAttributes; /*`json:"volumeAttributes,omitempty" protobuf:"bytes,4,rep,name=volumeAttributes"`*/
    public ж<LocalObjectReference> NodePublishSecretRef; /*`json:"nodePublishSecretRef,omitempty" protobuf:"bytes,5,opt,name=nodePublishSecretRef"`*/
}

partial struct EphemeralVolumeSource {
    public ж<PersistentVolumeClaimTemplate> VolumeClaimTemplate; /*`json:"volumeClaimTemplate,omitempty" protobuf:"bytes,1,opt,name=volumeClaimTemplate"`*/
}

partial struct PersistentVolumeClaimTemplate {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PersistentVolumeClaimSpec Spec; /*`json:"spec" protobuf:"bytes,2,name=spec"`*/
}

partial struct ContainerPort {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public int32 HostPort; /*`json:"hostPort,omitempty" protobuf:"varint,2,opt,name=hostPort"`*/
    public int32 ΔContainerPort; /*`json:"containerPort" protobuf:"varint,3,opt,name=containerPort"`*/
    public Protocol Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,4,opt,name=protocol,casttype=Protocol"`*/
    public @string HostIP; /*`json:"hostIP,omitempty" protobuf:"bytes,5,opt,name=hostIP"`*/
}

partial struct VolumeMount {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,2,opt,name=readOnly"`*/
    public ж<RecursiveReadOnlyMode> RecursiveReadOnly; /*`json:"recursiveReadOnly,omitempty" protobuf:"bytes,7,opt,name=recursiveReadOnly,casttype=RecursiveReadOnlyMode"`*/
    public @string MountPath; /*`json:"mountPath" protobuf:"bytes,3,opt,name=mountPath"`*/
    public @string SubPath; /*`json:"subPath,omitempty" protobuf:"bytes,4,opt,name=subPath"`*/
    public ж<MountPropagationMode> MountPropagation; /*`json:"mountPropagation,omitempty" protobuf:"bytes,5,opt,name=mountPropagation,casttype=MountPropagationMode"`*/
    public @string SubPathExpr; /*`json:"subPathExpr,omitempty" protobuf:"bytes,6,opt,name=subPathExpr"`*/
    public slice<@string> BindMountOptions; /*`json:"bindMountOptions,omitempty" protobuf:"bytes,8,rep,name=bindMountOptions"`*/
}

partial struct BindMountOption /*@string*/;

public static readonly BindMountOption BindMountOptionNoExec = "noexec"u8;
public static readonly BindMountOption BindMountOptionNoDev = "nodev"u8;
public static readonly BindMountOption BindMountOptionNoSUID = "nosuid"u8;

partial struct MountPropagationMode /*@string*/;

public static readonly MountPropagationMode MountPropagationNone = "None"u8;
public static readonly MountPropagationMode MountPropagationHostToContainer = "HostToContainer"u8;
public static readonly MountPropagationMode MountPropagationBidirectional = "Bidirectional"u8;

partial struct RecursiveReadOnlyMode /*@string*/;

public static readonly RecursiveReadOnlyMode RecursiveReadOnlyDisabled = "Disabled"u8;
public static readonly RecursiveReadOnlyMode RecursiveReadOnlyIfPossible = "IfPossible"u8;
public static readonly RecursiveReadOnlyMode RecursiveReadOnlyEnabled = "Enabled"u8;

partial struct VolumeDevice {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string DevicePath; /*`json:"devicePath" protobuf:"bytes,2,opt,name=devicePath"`*/
}

partial struct EnvVar {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Value; /*`json:"value,omitempty" protobuf:"bytes,2,opt,name=value"`*/
    public ж<EnvVarSource> ValueFrom; /*`json:"valueFrom,omitempty" protobuf:"bytes,3,opt,name=valueFrom"`*/
}

partial struct EnvVarSource {
    public ж<ObjectFieldSelector> FieldRef; /*`json:"fieldRef,omitempty" protobuf:"bytes,1,opt,name=fieldRef"`*/
    public ж<ResourceFieldSelector> ResourceFieldRef; /*`json:"resourceFieldRef,omitempty" protobuf:"bytes,2,opt,name=resourceFieldRef"`*/
    public ж<ConfigMapKeySelector> ConfigMapKeyRef; /*`json:"configMapKeyRef,omitempty" protobuf:"bytes,3,opt,name=configMapKeyRef"`*/
    public ж<SecretKeySelector> SecretKeyRef; /*`json:"secretKeyRef,omitempty" protobuf:"bytes,4,opt,name=secretKeyRef"`*/
    public ж<FileKeySelector> FileKeyRef; /*`json:"fileKeyRef,omitempty" protobuf:"bytes,5,opt,name=fileKeyRef"`*/
}

partial struct FileKeySelector {
    public @string VolumeName; /*`json:"volumeName" protobuf:"bytes,1,opt,name=volumeName"`*/
    public @string Path; /*`json:"path" protobuf:"bytes,2,opt,name=path"`*/
    public @string Key; /*`json:"key" protobuf:"bytes,3,opt,name=key"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,4,opt,name=optional"`*/
}

partial struct ObjectFieldSelector {
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,1,opt,name=apiVersion"`*/
    public @string FieldPath; /*`json:"fieldPath" protobuf:"bytes,2,opt,name=fieldPath"`*/
}

partial struct ResourceFieldSelector {
    public @string ContainerName; /*`json:"containerName,omitempty" protobuf:"bytes,1,opt,name=containerName"`*/
    public @string Resource; /*`json:"resource" protobuf:"bytes,2,opt,name=resource"`*/
    public resource.Quantity Divisor; /*`json:"divisor,omitempty" protobuf:"bytes,3,opt,name=divisor"`*/
}

partial struct ConfigMapKeySelector {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public @string Key; /*`json:"key" protobuf:"bytes,2,opt,name=key"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,3,opt,name=optional"`*/
}

partial struct SecretKeySelector {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public @string Key; /*`json:"key" protobuf:"bytes,2,opt,name=key"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,3,opt,name=optional"`*/
}

partial struct EnvFromSource {
    public @string Prefix; /*`json:"prefix,omitempty" protobuf:"bytes,1,opt,name=prefix"`*/
    public ж<ConfigMapEnvSource> ConfigMapRef; /*`json:"configMapRef,omitempty" protobuf:"bytes,2,opt,name=configMapRef"`*/
    public ж<SecretEnvSource> SecretRef; /*`json:"secretRef,omitempty" protobuf:"bytes,3,opt,name=secretRef"`*/
}

partial struct ConfigMapEnvSource {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,2,opt,name=optional"`*/
}

partial struct SecretEnvSource {
    /*embed*/ public LocalObjectReference LocalObjectReference; /*`json:"" protobuf:"bytes,1,opt,name=localObjectReference"`*/
    public ж<bool> Optional; /*`json:"optional,omitempty" protobuf:"varint,2,opt,name=optional"`*/
}

partial struct HTTPHeader {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Value; /*`json:"value" protobuf:"bytes,2,opt,name=value"`*/
}

partial struct HTTPProtocol /*@string*/;

public static readonly HTTPProtocol HTTPProtocolHTTP1 = "HTTP1"u8;
public static readonly HTTPProtocol HTTPProtocolHTTP2 = "HTTP2"u8;

partial struct HTTPGetAction {
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
    public intstr.IntOrString Port; /*`json:"port" protobuf:"bytes,2,opt,name=port"`*/
    public @string Host; /*`json:"host,omitempty" protobuf:"bytes,3,opt,name=host"`*/
    public URIScheme Scheme; /*`json:"scheme,omitempty" protobuf:"bytes,4,opt,name=scheme,casttype=URIScheme"`*/
    public slice<HTTPHeader> HTTPHeaders; /*`json:"httpHeaders,omitempty" protobuf:"bytes,5,rep,name=httpHeaders"`*/
    public ж<HTTPProtocol> Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,6,opt,name=protocol,casttype=HTTPProtocol"`*/
}

partial struct URIScheme /*@string*/;

public static readonly URIScheme URISchemeHTTP = "HTTP"u8;
public static readonly URIScheme URISchemeHTTPS = "HTTPS"u8;

partial struct TCPSocketAction {
    public intstr.IntOrString Port; /*`json:"port" protobuf:"bytes,1,opt,name=port"`*/
    public @string Host; /*`json:"host,omitempty" protobuf:"bytes,2,opt,name=host"`*/
}

partial struct GRPCAction {
    public int32 Port; /*`json:"port" protobuf:"bytes,1,opt,name=port"`*/
    public ж<@string> Service; /*`json:"service" protobuf:"bytes,2,opt,name=service"`*/
    public ж<GRPCProbeMode> Mode; /*`json:"mode,omitempty" protobuf:"bytes,3,opt,name=mode,casttype=GRPCProbeMode"`*/
}

partial struct GRPCProbeMode /*@string*/;

public static readonly GRPCProbeMode GRPCProbeModePlaintext = "Plaintext"u8;
public static readonly GRPCProbeMode GRPCProbeModeTLS = "TLS"u8;

partial struct ExecAction {
    public slice<@string> Command; /*`json:"command,omitempty" protobuf:"bytes,1,rep,name=command"`*/
}

partial struct SleepAction {
    public int64 Seconds; /*`json:"seconds" protobuf:"bytes,1,opt,name=seconds"`*/
}

partial struct Probe {
    /*embed*/ public ProbeHandler ProbeHandler; /*`json:"" protobuf:"bytes,1,opt,name=handler"`*/
    public int32 InitialDelaySeconds; /*`json:"initialDelaySeconds,omitempty" protobuf:"varint,2,opt,name=initialDelaySeconds"`*/
    public int32 TimeoutSeconds; /*`json:"timeoutSeconds,omitempty" protobuf:"varint,3,opt,name=timeoutSeconds"`*/
    public int32 PeriodSeconds; /*`json:"periodSeconds,omitempty" protobuf:"varint,4,opt,name=periodSeconds"`*/
    public int32 SuccessThreshold; /*`json:"successThreshold,omitempty" protobuf:"varint,5,opt,name=successThreshold"`*/
    public int32 FailureThreshold; /*`json:"failureThreshold,omitempty" protobuf:"varint,6,opt,name=failureThreshold"`*/
    public ж<int64> TerminationGracePeriodSeconds; /*`json:"terminationGracePeriodSeconds,omitempty" protobuf:"varint,7,opt,name=terminationGracePeriodSeconds"`*/
}

partial struct PullPolicy /*@string*/;

public static readonly PullPolicy PullAlways = "Always"u8;
public static readonly PullPolicy PullNever = "Never"u8;
public static readonly PullPolicy PullIfNotPresent = "IfNotPresent"u8;

partial struct ResourceResizeRestartPolicy /*@string*/;

public static readonly ResourceResizeRestartPolicy NotRequired = "NotRequired"u8;
public static readonly ResourceResizeRestartPolicy RestartContainer = "RestartContainer"u8;

partial struct ContainerResizePolicy {
    public ResourceName ResourceName; /*`json:"resourceName" protobuf:"bytes,1,opt,name=resourceName,casttype=ResourceName"`*/
    public ResourceResizeRestartPolicy RestartPolicy; /*`json:"restartPolicy" protobuf:"bytes,2,opt,name=restartPolicy,casttype=ResourceResizeRestartPolicy"`*/
}

partial struct PreemptionPolicy /*@string*/;

public static readonly PreemptionPolicy PreemptLowerPriority = "PreemptLowerPriority"u8;
public static readonly PreemptionPolicy PreemptNever = "Never"u8;

partial struct TerminationMessagePolicy /*@string*/;

public static readonly TerminationMessagePolicy TerminationMessageReadFile = "File"u8;
public static readonly TerminationMessagePolicy TerminationMessageFallbackToLogsOnError = "FallbackToLogsOnError"u8;

partial struct Capability /*@string*/;

partial struct Capabilities {
    public slice<Capability> Add; /*`json:"add,omitempty" protobuf:"bytes,1,rep,name=add,casttype=Capability"`*/
    public slice<Capability> Drop; /*`json:"drop,omitempty" protobuf:"bytes,2,rep,name=drop,casttype=Capability"`*/
}

partial struct ResourceRequirements {
    public ResourceList Limits; /*`json:"limits,omitempty" protobuf:"bytes,1,rep,name=limits,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Requests; /*`json:"requests,omitempty" protobuf:"bytes,2,rep,name=requests,casttype=ResourceList,castkey=ResourceName"`*/
    public slice<ResourceClaim> Claims; /*`json:"claims,omitempty" protobuf:"bytes,3,opt,name=claims"`*/
}

partial struct VolumeResourceRequirements {
    public ResourceList Limits; /*`json:"limits,omitempty" protobuf:"bytes,1,rep,name=limits,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Requests; /*`json:"requests,omitempty" protobuf:"bytes,2,rep,name=requests,casttype=ResourceList,castkey=ResourceName"`*/
}

partial struct ResourceClaim {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Request; /*`json:"request,omitempty" protobuf:"bytes,2,opt,name=request"`*/
}

public static readonly @string TerminationMessagePathDefault = "/dev/termination-log"u8;

partial struct Container {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Image; /*`json:"image,omitempty" protobuf:"bytes,2,opt,name=image"`*/
    public slice<@string> Command; /*`json:"command,omitempty" protobuf:"bytes,3,rep,name=command"`*/
    public slice<@string> Args; /*`json:"args,omitempty" protobuf:"bytes,4,rep,name=args"`*/
    public @string WorkingDir; /*`json:"workingDir,omitempty" protobuf:"bytes,5,opt,name=workingDir"`*/
    public slice<ContainerPort> Ports; /*`json:"ports,omitempty" patchStrategy:"merge" patchMergeKey:"containerPort" protobuf:"bytes,6,rep,name=ports"`*/
    public slice<EnvFromSource> EnvFrom; /*`json:"envFrom,omitempty" protobuf:"bytes,19,rep,name=envFrom"`*/
    public slice<EnvVar> Env; /*`json:"env,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,7,rep,name=env"`*/
    public ResourceRequirements Resources; /*`json:"resources,omitempty" protobuf:"bytes,8,opt,name=resources"`*/
    public slice<ContainerResizePolicy> ResizePolicy; /*`json:"resizePolicy,omitempty" protobuf:"bytes,23,rep,name=resizePolicy"`*/
    public ж<ContainerRestartPolicy> RestartPolicy; /*`json:"restartPolicy,omitempty" protobuf:"bytes,24,opt,name=restartPolicy,casttype=ContainerRestartPolicy"`*/
    public slice<ContainerRestartRule> RestartPolicyRules; /*`json:"restartPolicyRules,omitempty" protobuf:"bytes,25,rep,name=restartPolicyRules"`*/
    public slice<VolumeMount> VolumeMounts; /*`json:"volumeMounts,omitempty" patchStrategy:"merge" patchMergeKey:"mountPath" protobuf:"bytes,9,rep,name=volumeMounts"`*/
    public slice<VolumeDevice> VolumeDevices; /*`json:"volumeDevices,omitempty" patchStrategy:"merge" patchMergeKey:"devicePath" protobuf:"bytes,21,rep,name=volumeDevices"`*/
    public ж<Probe> LivenessProbe; /*`json:"livenessProbe,omitempty" protobuf:"bytes,10,opt,name=livenessProbe"`*/
    public ж<Probe> ReadinessProbe; /*`json:"readinessProbe,omitempty" protobuf:"bytes,11,opt,name=readinessProbe"`*/
    public ж<Probe> StartupProbe; /*`json:"startupProbe,omitempty" protobuf:"bytes,22,opt,name=startupProbe"`*/
    public ж<Lifecycle> Lifecycle; /*`json:"lifecycle,omitempty" protobuf:"bytes,12,opt,name=lifecycle"`*/
    public @string TerminationMessagePath; /*`json:"terminationMessagePath,omitempty" protobuf:"bytes,13,opt,name=terminationMessagePath"`*/
    public TerminationMessagePolicy TerminationMessagePolicy; /*`json:"terminationMessagePolicy,omitempty" protobuf:"bytes,20,opt,name=terminationMessagePolicy,casttype=TerminationMessagePolicy"`*/
    public PullPolicy ImagePullPolicy; /*`json:"imagePullPolicy,omitempty" protobuf:"bytes,14,opt,name=imagePullPolicy,casttype=PullPolicy"`*/
    public ж<SecurityContext> SecurityContext; /*`json:"securityContext,omitempty" protobuf:"bytes,15,opt,name=securityContext"`*/
    public bool Stdin; /*`json:"stdin,omitempty" protobuf:"varint,16,opt,name=stdin"`*/
    public bool StdinOnce; /*`json:"stdinOnce,omitempty" protobuf:"varint,17,opt,name=stdinOnce"`*/
    public bool TTY; /*`json:"tty,omitempty" protobuf:"varint,18,opt,name=tty"`*/
}

partial struct ProbeHandler {
    public ж<ExecAction> Exec; /*`json:"exec,omitempty" protobuf:"bytes,1,opt,name=exec"`*/
    public ж<HTTPGetAction> HTTPGet; /*`json:"httpGet,omitempty" protobuf:"bytes,2,opt,name=httpGet"`*/
    public ж<TCPSocketAction> TCPSocket; /*`json:"tcpSocket,omitempty" protobuf:"bytes,3,opt,name=tcpSocket"`*/
    public ж<GRPCAction> GRPC; /*`json:"grpc,omitempty" protobuf:"bytes,4,opt,name=grpc"`*/
}

partial struct LifecycleHandler {
    public ж<ExecAction> Exec; /*`json:"exec,omitempty" protobuf:"bytes,1,opt,name=exec"`*/
    public ж<HTTPGetAction> HTTPGet; /*`json:"httpGet,omitempty" protobuf:"bytes,2,opt,name=httpGet"`*/
    public ж<TCPSocketAction> TCPSocket; /*`json:"tcpSocket,omitempty" protobuf:"bytes,3,opt,name=tcpSocket"`*/
    public ж<SleepAction> Sleep; /*`json:"sleep,omitempty" protobuf:"bytes,4,opt,name=sleep"`*/
}

partial struct Signal /*@string*/;

public static readonly Signal SIGABRT = "SIGABRT"u8;
public static readonly Signal SIGALRM = "SIGALRM"u8;
public static readonly Signal SIGBUS = "SIGBUS"u8;
public static readonly Signal SIGCHLD = "SIGCHLD"u8;
public static readonly Signal SIGCLD = "SIGCLD"u8;
public static readonly Signal SIGCONT = "SIGCONT"u8;
public static readonly Signal SIGFPE = "SIGFPE"u8;
public static readonly Signal SIGHUP = "SIGHUP"u8;
public static readonly Signal SIGILL = "SIGILL"u8;
public static readonly Signal SIGINT = "SIGINT"u8;
public static readonly Signal SIGIO = "SIGIO"u8;
public static readonly Signal SIGIOT = "SIGIOT"u8;
public static readonly Signal SIGKILL = "SIGKILL"u8;
public static readonly Signal SIGPIPE = "SIGPIPE"u8;
public static readonly Signal SIGPOLL = "SIGPOLL"u8;
public static readonly Signal SIGPROF = "SIGPROF"u8;
public static readonly Signal SIGPWR = "SIGPWR"u8;
public static readonly Signal SIGQUIT = "SIGQUIT"u8;
public static readonly Signal SIGSEGV = "SIGSEGV"u8;
public static readonly Signal SIGSTKFLT = "SIGSTKFLT"u8;
public static readonly Signal SIGSTOP = "SIGSTOP"u8;
public static readonly Signal SIGSYS = "SIGSYS"u8;
public static readonly Signal SIGTERM = "SIGTERM"u8;
public static readonly Signal SIGTRAP = "SIGTRAP"u8;
public static readonly Signal SIGTSTP = "SIGTSTP"u8;
public static readonly Signal SIGTTIN = "SIGTTIN"u8;
public static readonly Signal SIGTTOU = "SIGTTOU"u8;
public static readonly Signal SIGURG = "SIGURG"u8;
public static readonly Signal SIGUSR1 = "SIGUSR1"u8;
public static readonly Signal SIGUSR2 = "SIGUSR2"u8;
public static readonly Signal SIGVTALRM = "SIGVTALRM"u8;
public static readonly Signal SIGWINCH = "SIGWINCH"u8;
public static readonly Signal SIGXCPU = "SIGXCPU"u8;
public static readonly Signal SIGXFSZ = "SIGXFSZ"u8;
public static readonly Signal SIGRTMIN = "SIGRTMIN"u8;
public static readonly Signal SIGRTMINPLUS1 = "SIGRTMIN+1"u8;
public static readonly Signal SIGRTMINPLUS2 = "SIGRTMIN+2"u8;
public static readonly Signal SIGRTMINPLUS3 = "SIGRTMIN+3"u8;
public static readonly Signal SIGRTMINPLUS4 = "SIGRTMIN+4"u8;
public static readonly Signal SIGRTMINPLUS5 = "SIGRTMIN+5"u8;
public static readonly Signal SIGRTMINPLUS6 = "SIGRTMIN+6"u8;
public static readonly Signal SIGRTMINPLUS7 = "SIGRTMIN+7"u8;
public static readonly Signal SIGRTMINPLUS8 = "SIGRTMIN+8"u8;
public static readonly Signal SIGRTMINPLUS9 = "SIGRTMIN+9"u8;
public static readonly Signal SIGRTMINPLUS10 = "SIGRTMIN+10"u8;
public static readonly Signal SIGRTMINPLUS11 = "SIGRTMIN+11"u8;
public static readonly Signal SIGRTMINPLUS12 = "SIGRTMIN+12"u8;
public static readonly Signal SIGRTMINPLUS13 = "SIGRTMIN+13"u8;
public static readonly Signal SIGRTMINPLUS14 = "SIGRTMIN+14"u8;
public static readonly Signal SIGRTMINPLUS15 = "SIGRTMIN+15"u8;
public static readonly Signal SIGRTMAXMINUS14 = "SIGRTMAX-14"u8;
public static readonly Signal SIGRTMAXMINUS13 = "SIGRTMAX-13"u8;
public static readonly Signal SIGRTMAXMINUS12 = "SIGRTMAX-12"u8;
public static readonly Signal SIGRTMAXMINUS11 = "SIGRTMAX-11"u8;
public static readonly Signal SIGRTMAXMINUS10 = "SIGRTMAX-10"u8;
public static readonly Signal SIGRTMAXMINUS9 = "SIGRTMAX-9"u8;
public static readonly Signal SIGRTMAXMINUS8 = "SIGRTMAX-8"u8;
public static readonly Signal SIGRTMAXMINUS7 = "SIGRTMAX-7"u8;
public static readonly Signal SIGRTMAXMINUS6 = "SIGRTMAX-6"u8;
public static readonly Signal SIGRTMAXMINUS5 = "SIGRTMAX-5"u8;
public static readonly Signal SIGRTMAXMINUS4 = "SIGRTMAX-4"u8;
public static readonly Signal SIGRTMAXMINUS3 = "SIGRTMAX-3"u8;
public static readonly Signal SIGRTMAXMINUS2 = "SIGRTMAX-2"u8;
public static readonly Signal SIGRTMAXMINUS1 = "SIGRTMAX-1"u8;
public static readonly Signal SIGRTMAX = "SIGRTMAX"u8;

partial struct Lifecycle {
    public ж<LifecycleHandler> PostStart; /*`json:"postStart,omitempty" protobuf:"bytes,1,opt,name=postStart"`*/
    public ж<LifecycleHandler> PreStop; /*`json:"preStop,omitempty" protobuf:"bytes,2,opt,name=preStop"`*/
    public ж<Signal> StopSignal; /*`json:"stopSignal,omitempty" protobuf:"bytes,3,opt,name=stopSignal"`*/
}

partial struct ConditionStatus /*@string*/;

public static readonly ConditionStatus ConditionTrue = "True"u8;
public static readonly ConditionStatus ConditionFalse = "False"u8;
public static readonly ConditionStatus ConditionUnknown = "Unknown"u8;

partial struct ContainerStateWaiting {
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,1,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,2,opt,name=message"`*/
}

partial struct ContainerStateRunning {
    public metav1.Time StartedAt; /*`json:"startedAt,omitempty" protobuf:"bytes,1,opt,name=startedAt"`*/
}

partial struct ContainerStateTerminated {
    public int32 ExitCode; /*`json:"exitCode" protobuf:"varint,1,opt,name=exitCode"`*/
    public int32 Signal; /*`json:"signal,omitempty" protobuf:"varint,2,opt,name=signal"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,3,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,4,opt,name=message"`*/
    public metav1.Time StartedAt; /*`json:"startedAt,omitempty" protobuf:"bytes,5,opt,name=startedAt"`*/
    public metav1.Time FinishedAt; /*`json:"finishedAt,omitempty" protobuf:"bytes,6,opt,name=finishedAt"`*/
    public @string ContainerID; /*`json:"containerID,omitempty" protobuf:"bytes,7,opt,name=containerID"`*/
}

partial struct ContainerState {
    public ж<ContainerStateWaiting> Waiting; /*`json:"waiting,omitempty" protobuf:"bytes,1,opt,name=waiting"`*/
    public ж<ContainerStateRunning> Running; /*`json:"running,omitempty" protobuf:"bytes,2,opt,name=running"`*/
    public ж<ContainerStateTerminated> Terminated; /*`json:"terminated,omitempty" protobuf:"bytes,3,opt,name=terminated"`*/
}

partial struct ContainerStatus {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ContainerState State; /*`json:"state,omitempty" protobuf:"bytes,2,opt,name=state"`*/
    public ContainerState LastTerminationState; /*`json:"lastState,omitempty" protobuf:"bytes,3,opt,name=lastState"`*/
    public bool Ready; /*`json:"ready" protobuf:"varint,4,opt,name=ready"`*/
    public int32 RestartCount; /*`json:"restartCount" protobuf:"varint,5,opt,name=restartCount"`*/
    public @string Image; /*`json:"image" protobuf:"bytes,6,opt,name=image"`*/
    public @string ImageID; /*`json:"imageID" protobuf:"bytes,7,opt,name=imageID"`*/
    public @string ContainerID; /*`json:"containerID,omitempty" protobuf:"bytes,8,opt,name=containerID"`*/
    public ж<bool> Started; /*`json:"started,omitempty" protobuf:"varint,9,opt,name=started"`*/
    public ResourceList AllocatedResources; /*`json:"allocatedResources,omitempty" protobuf:"bytes,10,rep,name=allocatedResources,casttype=ResourceList,castkey=ResourceName"`*/
    public ж<ResourceRequirements> Resources; /*`json:"resources,omitempty" protobuf:"bytes,11,opt,name=resources"`*/
    public slice<VolumeMountStatus> VolumeMounts; /*`json:"volumeMounts,omitempty" patchStrategy:"merge" patchMergeKey:"mountPath" protobuf:"bytes,12,rep,name=volumeMounts"`*/
    public ж<ContainerUser> User; /*`json:"user,omitempty" protobuf:"bytes,13,opt,name=user,casttype=ContainerUser"`*/
    public slice<ResourceStatus> AllocatedResourcesStatus; /*`json:"allocatedResourcesStatus,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,14,rep,name=allocatedResourcesStatus"`*/
    public ж<Signal> StopSignal; /*`json:"stopSignal,omitempty" protobuf:"bytes,15,opt,name=stopSignal"`*/
}

partial struct ResourceStatus {
    public ResourceName Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public slice<ResourceHealth> Resources; /*`json:"resources,omitempty" protobuf:"bytes,2,rep,name=resources"`*/
}

partial struct ResourceHealthStatus /*@string*/;

public static readonly ResourceHealthStatus ResourceHealthStatusHealthy = "Healthy"u8;
public static readonly ResourceHealthStatus ResourceHealthStatusUnhealthy = "Unhealthy"u8;
public static readonly ResourceHealthStatus ResourceHealthStatusUnknown = "Unknown"u8;

public static UntypedInt ResourceHealthMessageMaxLength => 1024;

partial struct ResourceID /*@string*/;

partial struct ResourceHealth {
    public ResourceID ResourceID; /*`json:"resourceID" protobuf:"bytes,1,opt,name=resourceID"`*/
    public ResourceHealthStatus Health; /*`json:"health,omitempty" protobuf:"bytes,2,name=health"`*/
    public ж<@string> Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct ContainerUser {
    public ж<LinuxContainerUser> Linux; /*`json:"linux,omitempty" protobuf:"bytes,1,opt,name=linux,casttype=LinuxContainerUser"`*/
}

partial struct LinuxContainerUser {
    public int64 UID; /*`json:"uid" protobuf:"varint,1,name=uid"`*/
    public int64 GID; /*`json:"gid" protobuf:"varint,2,name=gid"`*/
    public slice<int64> SupplementalGroups; /*`json:"supplementalGroups,omitempty" protobuf:"varint,3,rep,name=supplementalGroups"`*/
}

partial struct PodPhase /*@string*/;

public static readonly PodPhase PodPending = "Pending"u8;
public static readonly PodPhase PodRunning = "Running"u8;
public static readonly PodPhase PodSucceeded = "Succeeded"u8;
public static readonly PodPhase PodFailed = "Failed"u8;
public static readonly PodPhase PodUnknown = "Unknown"u8;

partial struct PodConditionType /*@string*/;

public static readonly PodConditionType ContainersReady = "ContainersReady"u8;
public static readonly PodConditionType PodInitialized = "Initialized"u8;
public static readonly PodConditionType PodReady = "Ready"u8;
public static readonly PodConditionType PodScheduled = "PodScheduled"u8;
public static readonly PodConditionType DisruptionTarget = "DisruptionTarget"u8;
public static readonly PodConditionType PodReadyToStartContainers = "PodReadyToStartContainers"u8;
public static readonly PodConditionType PodResizePending = "PodResizePending"u8;
public static readonly PodConditionType PodResizeInProgress = "PodResizeInProgress"u8;
public static readonly PodConditionType AllContainersRestarting = "AllContainersRestarting"u8;

public static readonly @string PodReasonUnschedulable = "Unschedulable"u8;
public static readonly @string PodReasonSchedulingGated = "SchedulingGated"u8;
public static readonly @string PodReasonSchedulerError = "SchedulerError"u8;
public static readonly @string PodReasonTerminationByKubelet = "TerminationByKubelet"u8;
public static readonly @string PodReasonPreemptionByScheduler = "PreemptionByScheduler"u8;
public static readonly @string PodReasonDeferred = "Deferred"u8;
public static readonly @string PodReasonInfeasible = "Infeasible"u8;
public static readonly @string PodReasonError = "Error"u8;

partial struct PodCondition {
    public PodConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=PodConditionType"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,7,opt,name=observedGeneration"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastProbeTime; /*`json:"lastProbeTime,omitempty" protobuf:"bytes,3,opt,name=lastProbeTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct PodResizeStatus /*@string*/;

public static readonly PodResizeStatus PodResizeStatusInProgress = "InProgress"u8;
public static readonly PodResizeStatus PodResizeStatusDeferred = "Deferred"u8;
public static readonly PodResizeStatus PodResizeStatusInfeasible = "Infeasible"u8;

partial struct VolumeMountStatus {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string MountPath; /*`json:"mountPath" protobuf:"bytes,2,opt,name=mountPath"`*/
    public bool ReadOnly; /*`json:"readOnly,omitempty" protobuf:"varint,3,opt,name=readOnly"`*/
    public ж<RecursiveReadOnlyMode> RecursiveReadOnly; /*`json:"recursiveReadOnly,omitempty" protobuf:"bytes,4,opt,name=recursiveReadOnly,casttype=RecursiveReadOnlyMode"`*/
    public ж<VolumeStatus> VolumeStatus; /*`json:"volumeStatus,omitempty" protobuf:"bytes,5,opt,name=volumeStatus"`*/
}

partial struct VolumeStatus {
    public ж<ImageVolumeStatus> Image; /*`json:"image,omitempty" protobuf:"bytes,1,opt,name=image"`*/
}

partial struct ImageVolumeStatus {
    public @string ImageRef; /*`json:"imageRef,omitempty" protobuf:"bytes,1,opt,name=imageRef"`*/
}

partial struct RestartPolicy /*@string*/;

public static readonly RestartPolicy RestartPolicyAlways = "Always"u8;
public static readonly RestartPolicy RestartPolicyOnFailure = "OnFailure"u8;
public static readonly RestartPolicy RestartPolicyNever = "Never"u8;

partial struct ContainerRestartPolicy /*@string*/;

public static readonly ContainerRestartPolicy ContainerRestartPolicyAlways = "Always"u8;
public static readonly ContainerRestartPolicy ContainerRestartPolicyNever = "Never"u8;
public static readonly ContainerRestartPolicy ContainerRestartPolicyOnFailure = "OnFailure"u8;

partial struct ContainerRestartRule {
    public ContainerRestartRuleAction Action; /*`json:"action,omitempty" proto:"bytes,1,opt,name=action" protobuf:"bytes,1,opt,name=action,casttype=ContainerRestartRuleAction"`*/
    public ж<ContainerRestartRuleOnExitCodes> ExitCodes; /*`json:"exitCodes,omitempty" proto:"bytes,2,opt,name=exitCodes" protobuf:"bytes,2,opt,name=exitCodes"`*/
}

partial struct ContainerRestartRuleAction /*@string*/;

public static readonly ContainerRestartRuleAction ContainerRestartRuleActionRestart = "Restart"u8;
public static readonly ContainerRestartRuleAction ContainerRestartRuleActionRestartAllContainers = "RestartAllContainers"u8;

partial struct ContainerRestartRuleOnExitCodes {
    public ContainerRestartRuleOnExitCodesOperator Operator; /*`json:"operator,omitempty" proto:"bytes,1,opt,name=operator" protobuf:"bytes,1,opt,name=operator,casttype=ContainerRestartRuleOnExitCodesOperator"`*/
    public slice<int32> Values; /*`json:"values,omitempty" proto:"varint,2,rep,name=values" protobuf:"varint,2,rep,name=values"`*/
}

partial struct ContainerRestartRuleOnExitCodesOperator /*@string*/;

public static readonly ContainerRestartRuleOnExitCodesOperator ContainerRestartRuleOnExitCodesOpIn = "In"u8;
public static readonly ContainerRestartRuleOnExitCodesOperator ContainerRestartRuleOnExitCodesOpNotIn = "NotIn"u8;

partial struct DNSPolicy /*@string*/;

public static readonly DNSPolicy DNSClusterFirstWithHostNet = "ClusterFirstWithHostNet"u8;
public static readonly DNSPolicy DNSClusterFirst = "ClusterFirst"u8;
public static readonly DNSPolicy DNSDefault = "Default"u8;
public static readonly DNSPolicy DNSNone = "None"u8;

public static UntypedInt DefaultTerminationGracePeriodSeconds => 30;

partial struct NodeSelector {
    public slice<NodeSelectorTerm> NodeSelectorTerms; /*`json:"nodeSelectorTerms" protobuf:"bytes,1,rep,name=nodeSelectorTerms"`*/
}

partial struct NodeSelectorTerm {
    public slice<NodeSelectorRequirement> MatchExpressions; /*`json:"matchExpressions,omitempty" protobuf:"bytes,1,rep,name=matchExpressions"`*/
    public slice<NodeSelectorRequirement> MatchFields; /*`json:"matchFields,omitempty" protobuf:"bytes,2,rep,name=matchFields"`*/
}

partial struct NodeSelectorRequirement {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public NodeSelectorOperator Operator; /*`json:"operator" protobuf:"bytes,2,opt,name=operator,casttype=NodeSelectorOperator"`*/
    public slice<@string> Values; /*`json:"values,omitempty" protobuf:"bytes,3,rep,name=values"`*/
}

partial struct NodeSelectorOperator /*@string*/;

public static readonly NodeSelectorOperator NodeSelectorOpIn = "In"u8;
public static readonly NodeSelectorOperator NodeSelectorOpNotIn = "NotIn"u8;
public static readonly NodeSelectorOperator NodeSelectorOpExists = "Exists"u8;
public static readonly NodeSelectorOperator NodeSelectorOpDoesNotExist = "DoesNotExist"u8;
public static readonly NodeSelectorOperator NodeSelectorOpGt = "Gt"u8;
public static readonly NodeSelectorOperator NodeSelectorOpLt = "Lt"u8;

partial struct TopologySelectorTerm {
    public slice<TopologySelectorLabelRequirement> MatchLabelExpressions; /*`json:"matchLabelExpressions,omitempty" protobuf:"bytes,1,rep,name=matchLabelExpressions"`*/
}

partial struct TopologySelectorLabelRequirement {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public slice<@string> Values; /*`json:"values" protobuf:"bytes,2,rep,name=values"`*/
}

partial struct Affinity {
    public ж<NodeAffinity> NodeAffinity; /*`json:"nodeAffinity,omitempty" protobuf:"bytes,1,opt,name=nodeAffinity"`*/
    public ж<PodAffinity> PodAffinity; /*`json:"podAffinity,omitempty" protobuf:"bytes,2,opt,name=podAffinity"`*/
    public ж<PodAntiAffinity> PodAntiAffinity; /*`json:"podAntiAffinity,omitempty" protobuf:"bytes,3,opt,name=podAntiAffinity"`*/
}

partial struct PodAffinity {
    public slice<PodAffinityTerm> RequiredDuringSchedulingIgnoredDuringExecution; /*`json:"requiredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,1,rep,name=requiredDuringSchedulingIgnoredDuringExecution"`*/
    public slice<WeightedPodAffinityTerm> PreferredDuringSchedulingIgnoredDuringExecution; /*`json:"preferredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,2,rep,name=preferredDuringSchedulingIgnoredDuringExecution"`*/
}

partial struct PodAntiAffinity {
    public slice<PodAffinityTerm> RequiredDuringSchedulingIgnoredDuringExecution; /*`json:"requiredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,1,rep,name=requiredDuringSchedulingIgnoredDuringExecution"`*/
    public slice<WeightedPodAffinityTerm> PreferredDuringSchedulingIgnoredDuringExecution; /*`json:"preferredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,2,rep,name=preferredDuringSchedulingIgnoredDuringExecution"`*/
}

partial struct WeightedPodAffinityTerm {
    public int32 Weight; /*`json:"weight" protobuf:"varint,1,opt,name=weight"`*/
    public PodAffinityTerm PodAffinityTerm; /*`json:"podAffinityTerm" protobuf:"bytes,2,opt,name=podAffinityTerm"`*/
}

partial struct PodAffinityTerm {
    public ж<metav1.LabelSelector> LabelSelector; /*`json:"labelSelector,omitempty" protobuf:"bytes,1,opt,name=labelSelector"`*/
    public slice<@string> Namespaces; /*`json:"namespaces,omitempty" protobuf:"bytes,2,rep,name=namespaces"`*/
    public @string TopologyKey; /*`json:"topologyKey" protobuf:"bytes,3,opt,name=topologyKey"`*/
    public ж<metav1.LabelSelector> NamespaceSelector; /*`json:"namespaceSelector,omitempty" protobuf:"bytes,4,opt,name=namespaceSelector"`*/
    public slice<@string> MatchLabelKeys; /*`json:"matchLabelKeys,omitempty" protobuf:"bytes,5,opt,name=matchLabelKeys"`*/
    public slice<@string> MismatchLabelKeys; /*`json:"mismatchLabelKeys,omitempty" protobuf:"bytes,6,opt,name=mismatchLabelKeys"`*/
}

partial struct NodeAffinity {
    public ж<NodeSelector> RequiredDuringSchedulingIgnoredDuringExecution; /*`json:"requiredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,1,opt,name=requiredDuringSchedulingIgnoredDuringExecution"`*/
    public slice<PreferredSchedulingTerm> PreferredDuringSchedulingIgnoredDuringExecution; /*`json:"preferredDuringSchedulingIgnoredDuringExecution,omitempty" protobuf:"bytes,2,rep,name=preferredDuringSchedulingIgnoredDuringExecution"`*/
}

partial struct PreferredSchedulingTerm {
    public int32 Weight; /*`json:"weight" protobuf:"varint,1,opt,name=weight"`*/
    public NodeSelectorTerm Preference; /*`json:"preference" protobuf:"bytes,2,opt,name=preference"`*/
}

partial struct Taint {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
    public @string Value; /*`json:"value,omitempty" protobuf:"bytes,2,opt,name=value"`*/
    public TaintEffect Effect; /*`json:"effect" protobuf:"bytes,3,opt,name=effect,casttype=TaintEffect"`*/
    public ж<metav1.Time> TimeAdded; /*`json:"timeAdded,omitempty" protobuf:"bytes,4,opt,name=timeAdded"`*/
}

partial struct TaintEffect /*@string*/;

public static readonly TaintEffect TaintEffectNoSchedule = "NoSchedule"u8;
public static readonly TaintEffect TaintEffectPreferNoSchedule = "PreferNoSchedule"u8;
public static readonly TaintEffect TaintEffectNoExecute = "NoExecute"u8;

partial struct Toleration {
    public @string Key; /*`json:"key,omitempty" protobuf:"bytes,1,opt,name=key"`*/
    public TolerationOperator Operator; /*`json:"operator,omitempty" protobuf:"bytes,2,opt,name=operator,casttype=TolerationOperator"`*/
    public @string Value; /*`json:"value,omitempty" protobuf:"bytes,3,opt,name=value"`*/
    public TaintEffect Effect; /*`json:"effect,omitempty" protobuf:"bytes,4,opt,name=effect,casttype=TaintEffect"`*/
    public ж<int64> TolerationSeconds; /*`json:"tolerationSeconds,omitempty" protobuf:"varint,5,opt,name=tolerationSeconds"`*/
}

partial struct TolerationOperator /*@string*/;

public static readonly TolerationOperator TolerationOpExists = "Exists"u8;
public static readonly TolerationOperator TolerationOpEqual = "Equal"u8;
public static readonly TolerationOperator TolerationOpLt = "Lt"u8;
public static readonly TolerationOperator TolerationOpGt = "Gt"u8;

partial struct PodReadinessGate {
    public PodConditionType ConditionType; /*`json:"conditionType" protobuf:"bytes,1,opt,name=conditionType,casttype=PodConditionType"`*/
}

partial struct PodSpec {
    public slice<Volume> Volumes; /*`json:"volumes,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,1,rep,name=volumes"`*/
    public slice<Container> InitContainers; /*`json:"initContainers,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,20,rep,name=initContainers"`*/
    public slice<Container> Containers; /*`json:"containers" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,2,rep,name=containers"`*/
    public slice<EphemeralContainer> EphemeralContainers; /*`json:"ephemeralContainers,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,34,rep,name=ephemeralContainers"`*/
    public RestartPolicy RestartPolicy; /*`json:"restartPolicy,omitempty" protobuf:"bytes,3,opt,name=restartPolicy,casttype=RestartPolicy"`*/
    public ж<int64> TerminationGracePeriodSeconds; /*`json:"terminationGracePeriodSeconds,omitempty" protobuf:"varint,4,opt,name=terminationGracePeriodSeconds"`*/
    public ж<int64> ActiveDeadlineSeconds; /*`json:"activeDeadlineSeconds,omitempty" protobuf:"varint,5,opt,name=activeDeadlineSeconds"`*/
    public DNSPolicy DNSPolicy; /*`json:"dnsPolicy,omitempty" protobuf:"bytes,6,opt,name=dnsPolicy,casttype=DNSPolicy"`*/
    public map<@string, @string> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,7,rep,name=nodeSelector"`*/
    public @string ServiceAccountName; /*`json:"serviceAccountName,omitempty" protobuf:"bytes,8,opt,name=serviceAccountName"`*/
    public @string DeprecatedServiceAccount; /*`json:"serviceAccount,omitempty" protobuf:"bytes,9,opt,name=serviceAccount"`*/
    public ж<bool> AutomountServiceAccountToken; /*`json:"automountServiceAccountToken,omitempty" protobuf:"varint,21,opt,name=automountServiceAccountToken"`*/
    public @string NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,10,opt,name=nodeName"`*/
    public bool HostNetwork; /*`json:"hostNetwork,omitempty" protobuf:"varint,11,opt,name=hostNetwork"`*/
    public bool HostPID; /*`json:"hostPID,omitempty" protobuf:"varint,12,opt,name=hostPID"`*/
    public bool HostIPC; /*`json:"hostIPC,omitempty" protobuf:"varint,13,opt,name=hostIPC"`*/
    public ж<bool> ShareProcessNamespace; /*`json:"shareProcessNamespace,omitempty" protobuf:"varint,27,opt,name=shareProcessNamespace"`*/
    public ж<PodSecurityContext> SecurityContext; /*`json:"securityContext,omitempty" protobuf:"bytes,14,opt,name=securityContext"`*/
    public slice<LocalObjectReference> ImagePullSecrets; /*`json:"imagePullSecrets,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,15,rep,name=imagePullSecrets"`*/
    public @string Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,16,opt,name=hostname"`*/
    public @string Subdomain; /*`json:"subdomain,omitempty" protobuf:"bytes,17,opt,name=subdomain"`*/
    public ж<Affinity> Affinity; /*`json:"affinity,omitempty" protobuf:"bytes,18,opt,name=affinity"`*/
    public @string SchedulerName; /*`json:"schedulerName,omitempty" protobuf:"bytes,19,opt,name=schedulerName"`*/
    public slice<Toleration> Tolerations; /*`json:"tolerations,omitempty" protobuf:"bytes,22,opt,name=tolerations"`*/
    public slice<HostAlias> HostAliases; /*`json:"hostAliases,omitempty" patchStrategy:"merge" patchMergeKey:"ip" protobuf:"bytes,23,rep,name=hostAliases"`*/
    public @string PriorityClassName; /*`json:"priorityClassName,omitempty" protobuf:"bytes,24,opt,name=priorityClassName"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty" protobuf:"bytes,25,opt,name=priority"`*/
    public ж<PodDNSConfig> DNSConfig; /*`json:"dnsConfig,omitempty" protobuf:"bytes,26,opt,name=dnsConfig"`*/
    public slice<PodReadinessGate> ReadinessGates; /*`json:"readinessGates,omitempty" protobuf:"bytes,28,opt,name=readinessGates"`*/
    public ж<@string> RuntimeClassName; /*`json:"runtimeClassName,omitempty" protobuf:"bytes,29,opt,name=runtimeClassName"`*/
    public ж<bool> EnableServiceLinks; /*`json:"enableServiceLinks,omitempty" protobuf:"varint,30,opt,name=enableServiceLinks"`*/
    public ж<PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,31,opt,name=preemptionPolicy"`*/
    public ResourceList Overhead; /*`json:"overhead,omitempty" protobuf:"bytes,32,opt,name=overhead"`*/
    public slice<TopologySpreadConstraint> TopologySpreadConstraints; /*`json:"topologySpreadConstraints,omitempty" patchStrategy:"merge" patchMergeKey:"topologyKey" protobuf:"bytes,33,opt,name=topologySpreadConstraints"`*/
    public ж<bool> SetHostnameAsFQDN; /*`json:"setHostnameAsFQDN,omitempty" protobuf:"varint,35,opt,name=setHostnameAsFQDN"`*/
    public ж<PodOS> OS; /*`json:"os,omitempty" protobuf:"bytes,36,opt,name=os"`*/
    public ж<bool> HostUsers; /*`json:"hostUsers,omitempty" protobuf:"bytes,37,opt,name=hostUsers"`*/
    public slice<PodSchedulingGate> SchedulingGates; /*`json:"schedulingGates,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,38,opt,name=schedulingGates"`*/
    public slice<PodResourceClaim> ResourceClaims; /*`json:"resourceClaims,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,39,rep,name=resourceClaims"`*/
    public ж<ResourceRequirements> Resources; /*`json:"resources,omitempty" protobuf:"bytes,40,opt,name=resources"`*/
    public ж<@string> HostnameOverride; /*`json:"hostnameOverride,omitempty" protobuf:"bytes,41,opt,name=hostnameOverride"`*/
    public ж<PodSchedulingGroup> SchedulingGroup; /*`json:"schedulingGroup,omitempty" protobuf:"bytes,43,opt,name=schedulingGroup"`*/
    public slice<EvictionResponder> EvictionResponders; /*`json:"evictionResponders,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,44,rep,name=evictionResponders"`*/
}

partial struct PodResourceClaim {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty" protobuf:"bytes,3,opt,name=resourceClaimName"`*/
    public ж<@string> ResourceClaimTemplateName; /*`json:"resourceClaimTemplateName,omitempty" protobuf:"bytes,4,opt,name=resourceClaimTemplateName"`*/
}

partial struct PodResourceClaimStatus {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty" protobuf:"bytes,2,opt,name=resourceClaimName"`*/
}

partial struct PodExtendedResourceClaimStatus {
    public slice<ContainerExtendedResourceRequest> RequestMappings; /*`json:"requestMappings" protobuf:"bytes,1,rep,name=requestMappings"`*/
    public @string ResourceClaimName; /*`json:"resourceClaimName" protobuf:"bytes,2,name=resourceClaimName"`*/
}

partial struct ContainerExtendedResourceRequest {
    public @string ContainerName; /*`json:"containerName" protobuf:"bytes,1,name=containerName"`*/
    public @string ResourceName; /*`json:"resourceName" protobuf:"bytes,2,name=resourceName"`*/
    public @string RequestName; /*`json:"requestName" protobuf:"bytes,3,name=requestName"`*/
}

partial struct OSName /*@string*/;

public static readonly OSName Linux = "linux"u8;
public static readonly OSName Windows = "windows"u8;

partial struct PodOS {
    public OSName Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct PodSchedulingGate {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct PodSchedulingGroup {
    public ж<@string> PodGroupName; /*`json:"podGroupName,omitempty" protobuf:"bytes,1,opt,name=podGroupName"`*/
}

partial struct UnsatisfiableConstraintAction /*@string*/;

public static readonly UnsatisfiableConstraintAction DoNotSchedule = "DoNotSchedule"u8;
public static readonly UnsatisfiableConstraintAction ScheduleAnyway = "ScheduleAnyway"u8;

partial struct NodeInclusionPolicy /*@string*/;

public static readonly NodeInclusionPolicy NodeInclusionPolicyIgnore = "Ignore"u8;
public static readonly NodeInclusionPolicy NodeInclusionPolicyHonor = "Honor"u8;

partial struct TopologySpreadConstraint {
    public int32 MaxSkew; /*`json:"maxSkew" protobuf:"varint,1,opt,name=maxSkew"`*/
    public @string TopologyKey; /*`json:"topologyKey" protobuf:"bytes,2,opt,name=topologyKey"`*/
    public UnsatisfiableConstraintAction WhenUnsatisfiable; /*`json:"whenUnsatisfiable" protobuf:"bytes,3,opt,name=whenUnsatisfiable,casttype=UnsatisfiableConstraintAction"`*/
    public ж<metav1.LabelSelector> LabelSelector; /*`json:"labelSelector,omitempty" protobuf:"bytes,4,opt,name=labelSelector"`*/
    public ж<int32> MinDomains; /*`json:"minDomains,omitempty" protobuf:"varint,5,opt,name=minDomains"`*/
    public ж<NodeInclusionPolicy> NodeAffinityPolicy; /*`json:"nodeAffinityPolicy,omitempty" protobuf:"bytes,6,opt,name=nodeAffinityPolicy"`*/
    public ж<NodeInclusionPolicy> NodeTaintsPolicy; /*`json:"nodeTaintsPolicy,omitempty" protobuf:"bytes,7,opt,name=nodeTaintsPolicy"`*/
    public slice<@string> MatchLabelKeys; /*`json:"matchLabelKeys,omitempty" protobuf:"bytes,8,opt,name=matchLabelKeys"`*/
}

public const bool DefaultEnableServiceLinks = true;

partial struct HostAlias {
    public @string IP; /*`json:"ip" protobuf:"bytes,1,opt,name=ip"`*/
    public slice<@string> Hostnames; /*`json:"hostnames,omitempty" protobuf:"bytes,2,rep,name=hostnames"`*/
}

partial struct PodFSGroupChangePolicy /*@string*/;

public static readonly PodFSGroupChangePolicy FSGroupChangeOnRootMismatch = "OnRootMismatch"u8;
public static readonly PodFSGroupChangePolicy FSGroupChangeAlways = "Always"u8;

partial struct SupplementalGroupsPolicy /*@string*/;

public static readonly SupplementalGroupsPolicy SupplementalGroupsPolicyMerge = "Merge"u8;
public static readonly SupplementalGroupsPolicy SupplementalGroupsPolicyStrict = "Strict"u8;

partial struct PodSELinuxChangePolicy /*@string*/;

public static readonly PodSELinuxChangePolicy SELinuxChangePolicyRecursive = "Recursive"u8;
public static readonly PodSELinuxChangePolicy SELinuxChangePolicyMountOption = "MountOption"u8;

partial struct PodSecurityContext {
    public ж<SELinuxOptions> SELinuxOptions; /*`json:"seLinuxOptions,omitempty" protobuf:"bytes,1,opt,name=seLinuxOptions"`*/
    public ж<WindowsSecurityContextOptions> WindowsOptions; /*`json:"windowsOptions,omitempty" protobuf:"bytes,8,opt,name=windowsOptions"`*/
    public ж<int64> RunAsUser; /*`json:"runAsUser,omitempty" protobuf:"varint,2,opt,name=runAsUser"`*/
    public ж<int64> RunAsGroup; /*`json:"runAsGroup,omitempty" protobuf:"varint,6,opt,name=runAsGroup"`*/
    public ж<bool> RunAsNonRoot; /*`json:"runAsNonRoot,omitempty" protobuf:"varint,3,opt,name=runAsNonRoot"`*/
    public slice<int64> SupplementalGroups; /*`json:"supplementalGroups,omitempty" protobuf:"varint,4,rep,name=supplementalGroups"`*/
    public ж<SupplementalGroupsPolicy> SupplementalGroupsPolicy; /*`json:"supplementalGroupsPolicy,omitempty" protobuf:"bytes,12,opt,name=supplementalGroupsPolicy"`*/
    public ж<int64> FSGroup; /*`json:"fsGroup,omitempty" protobuf:"varint,5,opt,name=fsGroup"`*/
    public slice<Sysctl> Sysctls; /*`json:"sysctls,omitempty" protobuf:"bytes,7,rep,name=sysctls"`*/
    public ж<PodFSGroupChangePolicy> FSGroupChangePolicy; /*`json:"fsGroupChangePolicy,omitempty" protobuf:"bytes,9,opt,name=fsGroupChangePolicy"`*/
    public ж<SeccompProfile> SeccompProfile; /*`json:"seccompProfile,omitempty" protobuf:"bytes,10,opt,name=seccompProfile"`*/
    public ж<AppArmorProfile> AppArmorProfile; /*`json:"appArmorProfile,omitempty" protobuf:"bytes,11,opt,name=appArmorProfile"`*/
    public ж<PodSELinuxChangePolicy> SELinuxChangePolicy; /*`json:"seLinuxChangePolicy,omitempty" protobuf:"bytes,13,opt,name=seLinuxChangePolicy"`*/
}

partial struct SeccompProfile {
    public SeccompProfileType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=SeccompProfileType"`*/
    public ж<@string> LocalhostProfile; /*`json:"localhostProfile,omitempty" protobuf:"bytes,2,opt,name=localhostProfile"`*/
}

partial struct SeccompProfileType /*@string*/;

public static readonly SeccompProfileType SeccompProfileTypeUnconfined = "Unconfined"u8;
public static readonly SeccompProfileType SeccompProfileTypeRuntimeDefault = "RuntimeDefault"u8;
public static readonly SeccompProfileType SeccompProfileTypeLocalhost = "Localhost"u8;

partial struct AppArmorProfile {
    public AppArmorProfileType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=AppArmorProfileType"`*/
    public ж<@string> LocalhostProfile; /*`json:"localhostProfile,omitempty" protobuf:"bytes,2,opt,name=localhostProfile"`*/
}

partial struct AppArmorProfileType /*@string*/;

public static readonly AppArmorProfileType AppArmorProfileTypeUnconfined = "Unconfined"u8;
public static readonly AppArmorProfileType AppArmorProfileTypeRuntimeDefault = "RuntimeDefault"u8;
public static readonly AppArmorProfileType AppArmorProfileTypeLocalhost = "Localhost"u8;

partial struct PodQOSClass /*@string*/;

public static readonly PodQOSClass PodQOSGuaranteed = "Guaranteed"u8;
public static readonly PodQOSClass PodQOSBurstable = "Burstable"u8;
public static readonly PodQOSClass PodQOSBestEffort = "BestEffort"u8;

partial struct PodDNSConfig {
    public slice<@string> Nameservers; /*`json:"nameservers,omitempty" protobuf:"bytes,1,rep,name=nameservers"`*/
    public slice<@string> Searches; /*`json:"searches,omitempty" protobuf:"bytes,2,rep,name=searches"`*/
    public slice<PodDNSConfigOption> Options; /*`json:"options,omitempty" protobuf:"bytes,3,rep,name=options"`*/
}

partial struct PodDNSConfigOption {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public ж<@string> Value; /*`json:"value,omitempty" protobuf:"bytes,2,opt,name=value"`*/
}

partial struct PodIP {
    public @string IP; /*`json:"ip" protobuf:"bytes,1,opt,name=ip"`*/
}

partial struct HostIP {
    public @string IP; /*`json:"ip" protobuf:"bytes,1,opt,name=ip"`*/
}

partial struct EphemeralContainerCommon {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Image; /*`json:"image,omitempty" protobuf:"bytes,2,opt,name=image"`*/
    public slice<@string> Command; /*`json:"command,omitempty" protobuf:"bytes,3,rep,name=command"`*/
    public slice<@string> Args; /*`json:"args,omitempty" protobuf:"bytes,4,rep,name=args"`*/
    public @string WorkingDir; /*`json:"workingDir,omitempty" protobuf:"bytes,5,opt,name=workingDir"`*/
    public slice<ContainerPort> Ports; /*`json:"ports,omitempty" patchStrategy:"merge" patchMergeKey:"containerPort" protobuf:"bytes,6,rep,name=ports"`*/
    public slice<EnvFromSource> EnvFrom; /*`json:"envFrom,omitempty" protobuf:"bytes,19,rep,name=envFrom"`*/
    public slice<EnvVar> Env; /*`json:"env,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,7,rep,name=env"`*/
    public ResourceRequirements Resources; /*`json:"resources,omitempty" protobuf:"bytes,8,opt,name=resources"`*/
    public slice<ContainerResizePolicy> ResizePolicy; /*`json:"resizePolicy,omitempty" protobuf:"bytes,23,rep,name=resizePolicy"`*/
    public ж<ContainerRestartPolicy> RestartPolicy; /*`json:"restartPolicy,omitempty" protobuf:"bytes,24,opt,name=restartPolicy,casttype=ContainerRestartPolicy"`*/
    public slice<ContainerRestartRule> RestartPolicyRules; /*`json:"restartPolicyRules,omitempty" protobuf:"bytes,25,rep,name=restartPolicyRules"`*/
    public slice<VolumeMount> VolumeMounts; /*`json:"volumeMounts,omitempty" patchStrategy:"merge" patchMergeKey:"mountPath" protobuf:"bytes,9,rep,name=volumeMounts"`*/
    public slice<VolumeDevice> VolumeDevices; /*`json:"volumeDevices,omitempty" patchStrategy:"merge" patchMergeKey:"devicePath" protobuf:"bytes,21,rep,name=volumeDevices"`*/
    public ж<Probe> LivenessProbe; /*`json:"livenessProbe,omitempty" protobuf:"bytes,10,opt,name=livenessProbe"`*/
    public ж<Probe> ReadinessProbe; /*`json:"readinessProbe,omitempty" protobuf:"bytes,11,opt,name=readinessProbe"`*/
    public ж<Probe> StartupProbe; /*`json:"startupProbe,omitempty" protobuf:"bytes,22,opt,name=startupProbe"`*/
    public ж<Lifecycle> Lifecycle; /*`json:"lifecycle,omitempty" protobuf:"bytes,12,opt,name=lifecycle"`*/
    public @string TerminationMessagePath; /*`json:"terminationMessagePath,omitempty" protobuf:"bytes,13,opt,name=terminationMessagePath"`*/
    public TerminationMessagePolicy TerminationMessagePolicy; /*`json:"terminationMessagePolicy,omitempty" protobuf:"bytes,20,opt,name=terminationMessagePolicy,casttype=TerminationMessagePolicy"`*/
    public PullPolicy ImagePullPolicy; /*`json:"imagePullPolicy,omitempty" protobuf:"bytes,14,opt,name=imagePullPolicy,casttype=PullPolicy"`*/
    public ж<SecurityContext> SecurityContext; /*`json:"securityContext,omitempty" protobuf:"bytes,15,opt,name=securityContext"`*/
    public bool Stdin; /*`json:"stdin,omitempty" protobuf:"varint,16,opt,name=stdin"`*/
    public bool StdinOnce; /*`json:"stdinOnce,omitempty" protobuf:"varint,17,opt,name=stdinOnce"`*/
    public bool TTY; /*`json:"tty,omitempty" protobuf:"varint,18,opt,name=tty"`*/
}

internal static Container _ᴛ1ʗ = ((Container)new EphemeralContainerCommon());

partial struct EphemeralContainer {
    /*embed*/ public EphemeralContainerCommon EphemeralContainerCommon; /*`json:"" protobuf:"bytes,1,req"`*/
    public @string TargetContainerName; /*`json:"targetContainerName,omitempty" protobuf:"bytes,2,opt,name=targetContainerName"`*/
}

partial struct EvictionResponder {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ж<int32> Priority; /*`json:"priority" protobuf:"varint,2,opt,name=priority"`*/
}

partial struct PodStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,17,opt,name=observedGeneration"`*/
    public PodPhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,1,opt,name=phase,casttype=PodPhase"`*/
    public slice<PodCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,2,rep,name=conditions"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string NominatedNodeName; /*`json:"nominatedNodeName,omitempty" protobuf:"bytes,11,opt,name=nominatedNodeName"`*/
    public @string HostIP; /*`json:"hostIP,omitempty" protobuf:"bytes,5,opt,name=hostIP"`*/
    public slice<HostIP> HostIPs; /*`json:"hostIPs,omitempty" protobuf:"bytes,16,rep,name=hostIPs" patchStrategy:"merge" patchMergeKey:"ip"`*/
    public @string PodIP; /*`json:"podIP,omitempty" protobuf:"bytes,6,opt,name=podIP"`*/
    public slice<PodIP> PodIPs; /*`json:"podIPs,omitempty" protobuf:"bytes,12,rep,name=podIPs" patchStrategy:"merge" patchMergeKey:"ip"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty" protobuf:"bytes,7,opt,name=startTime"`*/
    public slice<ContainerStatus> InitContainerStatuses; /*`json:"initContainerStatuses,omitempty" protobuf:"bytes,10,rep,name=initContainerStatuses"`*/
    public slice<ContainerStatus> ContainerStatuses; /*`json:"containerStatuses,omitempty" protobuf:"bytes,8,rep,name=containerStatuses"`*/
    public PodQOSClass QOSClass; /*`json:"qosClass,omitempty" protobuf:"bytes,9,rep,name=qosClass"`*/
    public slice<ContainerStatus> EphemeralContainerStatuses; /*`json:"ephemeralContainerStatuses,omitempty" protobuf:"bytes,13,rep,name=ephemeralContainerStatuses"`*/
    public PodResizeStatus Resize; /*`json:"resize,omitempty" protobuf:"bytes,14,opt,name=resize,casttype=PodResizeStatus"`*/
    public slice<PodResourceClaimStatus> ResourceClaimStatuses; /*`json:"resourceClaimStatuses,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,15,rep,name=resourceClaimStatuses"`*/
    public ж<PodExtendedResourceClaimStatus> ExtendedResourceClaimStatus; /*`json:"extendedResourceClaimStatus,omitempty" protobuf:"bytes,18,opt,name=extendedResourceClaimStatus"`*/
    public ResourceList AllocatedResources; /*`json:"allocatedResources,omitempty" protobuf:"bytes,19,rep,name=allocatedResources,casttype=ResourceList,castkey=ResourceName"`*/
    public ж<ResourceRequirements> Resources; /*`json:"resources,omitempty" protobuf:"bytes,20,opt,name=resources"`*/
    public slice<NodeAllocatableResourceClaimStatus> NodeAllocatableResourceClaimStatuses; /*`json:"nodeAllocatableResourceClaimStatuses,omitempty" patchStrategy:"merge" patchMergeKey:"resourceClaimName" protobuf:"bytes,21,rep,name=nodeAllocatableResourceClaimStatuses"`*/
    public slice<PodVolumeHealth> VolumeHealth; /*`json:"volumeHealth,omitempty" protobuf:"bytes,22,rep,name=volumeHealth"`*/
}

partial struct Pod {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public PodStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PodList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Pod> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PodTemplateSpec {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct PodTemplate {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodTemplateSpec Template; /*`json:"template,omitempty" protobuf:"bytes,2,opt,name=template"`*/
}

partial struct PodTemplateList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PodTemplate> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ReplicationControllerSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,4,opt,name=minReadySeconds"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,rep,name=selector"`*/
    public ж<PodTemplateSpec> Template; /*`json:"template,omitempty" protobuf:"bytes,3,opt,name=template"`*/
}

partial struct ReplicationControllerStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 FullyLabeledReplicas; /*`json:"fullyLabeledReplicas,omitempty" protobuf:"varint,2,opt,name=fullyLabeledReplicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,4,opt,name=readyReplicas"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas,omitempty" protobuf:"varint,5,opt,name=availableReplicas"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,3,opt,name=observedGeneration"`*/
    public slice<ReplicationControllerCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,6,rep,name=conditions"`*/
}

partial struct ReplicationControllerConditionType /*@string*/;

public static readonly ReplicationControllerConditionType ReplicationControllerReplicaFailure = "ReplicaFailure"u8;

partial struct ReplicationControllerCondition {
    public ReplicationControllerConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=ReplicationControllerConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct ReplicationController {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ReplicationControllerSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ReplicationControllerStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ReplicationControllerList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ReplicationController> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ServiceAffinity /*@string*/;

public static readonly ServiceAffinity ServiceAffinityClientIP = "ClientIP"u8;
public static readonly ServiceAffinity ServiceAffinityNone = "None"u8;

public const int32 DefaultClientIPServiceAffinitySeconds = 10800;

partial struct SessionAffinityConfig {
    public ж<ClientIPConfig> ClientIP; /*`json:"clientIP,omitempty" protobuf:"bytes,1,opt,name=clientIP"`*/
}

partial struct ClientIPConfig {
    public ж<int32> TimeoutSeconds; /*`json:"timeoutSeconds,omitempty" protobuf:"varint,1,opt,name=timeoutSeconds"`*/
}

partial struct ServiceType /*@string*/;

public static readonly ServiceType ServiceTypeClusterIP = "ClusterIP"u8;
public static readonly ServiceType ServiceTypeNodePort = "NodePort"u8;
public static readonly ServiceType ServiceTypeLoadBalancer = "LoadBalancer"u8;
public static readonly ServiceType ServiceTypeExternalName = "ExternalName"u8;

partial struct ServiceInternalTrafficPolicy /*@string*/;

public static readonly ServiceInternalTrafficPolicy ServiceInternalTrafficPolicyCluster = "Cluster"u8;
public static readonly ServiceInternalTrafficPolicy ServiceInternalTrafficPolicyLocal = "Local"u8;

partial struct ServiceExternalTrafficPolicy /*@string*/;

public static readonly ServiceExternalTrafficPolicy ServiceExternalTrafficPolicyCluster = "Cluster"u8;
public static readonly ServiceExternalTrafficPolicy ServiceExternalTrafficPolicyLocal = "Local"u8;

public static readonly ServiceExternalTrafficPolicy ServiceExternalTrafficPolicyTypeLocal = "Local"u8;
public static readonly ServiceExternalTrafficPolicy ServiceExternalTrafficPolicyTypeCluster = "Cluster"u8;

public static readonly @string ServiceTrafficDistributionPreferSameZone = "PreferSameZone"u8;
public static readonly @string ServiceTrafficDistributionPreferSameNode = "PreferSameNode"u8;
public static readonly @string ServiceTrafficDistributionPreferClose = "PreferClose"u8;

public static readonly @string LoadBalancerPortsError = "LoadBalancerPortsError"u8;
public static readonly @string LoadBalancerPortsErrorReason = "LoadBalancerMixedProtocolNotSupported"u8;

partial struct ServiceStatus {
    public LoadBalancerStatus LoadBalancer; /*`json:"loadBalancer,omitempty" protobuf:"bytes,1,opt,name=loadBalancer"`*/
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,2,rep,name=conditions"`*/
}

partial struct LoadBalancerStatus {
    public slice<LoadBalancerIngress> Ingress; /*`json:"ingress,omitempty" protobuf:"bytes,1,rep,name=ingress"`*/
}

partial struct LoadBalancerIngress {
    public @string IP; /*`json:"ip,omitempty" protobuf:"bytes,1,opt,name=ip"`*/
    public @string Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,2,opt,name=hostname"`*/
    public ж<LoadBalancerIPMode> IPMode; /*`json:"ipMode,omitempty" protobuf:"bytes,3,opt,name=ipMode"`*/
    public slice<PortStatus> Ports; /*`json:"ports,omitempty" protobuf:"bytes,4,rep,name=ports"`*/
}

partial struct IPFamily /*@string*/;

public static readonly IPFamily IPv4Protocol = "IPv4"u8;
public static readonly IPFamily IPv6Protocol = "IPv6"u8;
public static readonly IPFamily IPFamilyUnknown = ""u8;

partial struct IPFamilyPolicy /*@string*/;

public static readonly IPFamilyPolicy IPFamilyPolicySingleStack = "SingleStack"u8;
public static readonly IPFamilyPolicy IPFamilyPolicyPreferDualStack = "PreferDualStack"u8;
public static readonly IPFamilyPolicy IPFamilyPolicyRequireDualStack = "RequireDualStack"u8;

partial struct ServiceSpec {
    public slice<ServicePort> Ports; /*`json:"ports,omitempty" patchStrategy:"merge" patchMergeKey:"port" protobuf:"bytes,1,rep,name=ports"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,rep,name=selector"`*/
    public @string ClusterIP; /*`json:"clusterIP,omitempty" protobuf:"bytes,3,opt,name=clusterIP"`*/
    public slice<@string> ClusterIPs; /*`json:"clusterIPs,omitempty" protobuf:"bytes,18,opt,name=clusterIPs"`*/
    public ServiceType Type; /*`json:"type,omitempty" protobuf:"bytes,4,opt,name=type,casttype=ServiceType"`*/
    public slice<@string> ExternalIPs; /*`json:"externalIPs,omitempty" protobuf:"bytes,5,rep,name=externalIPs"`*/
    public ServiceAffinity SessionAffinity; /*`json:"sessionAffinity,omitempty" protobuf:"bytes,7,opt,name=sessionAffinity,casttype=ServiceAffinity"`*/
    public @string LoadBalancerIP; /*`json:"loadBalancerIP,omitempty" protobuf:"bytes,8,opt,name=loadBalancerIP"`*/
    public slice<@string> LoadBalancerSourceRanges; /*`json:"loadBalancerSourceRanges,omitempty" protobuf:"bytes,9,opt,name=loadBalancerSourceRanges"`*/
    public @string ExternalName; /*`json:"externalName,omitempty" protobuf:"bytes,10,opt,name=externalName"`*/
    public ServiceExternalTrafficPolicy ExternalTrafficPolicy; /*`json:"externalTrafficPolicy,omitempty" protobuf:"bytes,11,opt,name=externalTrafficPolicy"`*/
    public int32 HealthCheckNodePort; /*`json:"healthCheckNodePort,omitempty" protobuf:"bytes,12,opt,name=healthCheckNodePort"`*/
    public bool PublishNotReadyAddresses; /*`json:"publishNotReadyAddresses,omitempty" protobuf:"varint,13,opt,name=publishNotReadyAddresses"`*/
    public ж<SessionAffinityConfig> SessionAffinityConfig; /*`json:"sessionAffinityConfig,omitempty" protobuf:"bytes,14,opt,name=sessionAffinityConfig"`*/
    public slice<IPFamily> IPFamilies; /*`json:"ipFamilies,omitempty" protobuf:"bytes,19,opt,name=ipFamilies,casttype=IPFamily"`*/
    public ж<IPFamilyPolicy> IPFamilyPolicy; /*`json:"ipFamilyPolicy,omitempty" protobuf:"bytes,17,opt,name=ipFamilyPolicy,casttype=IPFamilyPolicy"`*/
    public ж<bool> AllocateLoadBalancerNodePorts; /*`json:"allocateLoadBalancerNodePorts,omitempty" protobuf:"bytes,20,opt,name=allocateLoadBalancerNodePorts"`*/
    public ж<@string> LoadBalancerClass; /*`json:"loadBalancerClass,omitempty" protobuf:"bytes,21,opt,name=loadBalancerClass"`*/
    public ж<ServiceInternalTrafficPolicy> InternalTrafficPolicy; /*`json:"internalTrafficPolicy,omitempty" protobuf:"bytes,22,opt,name=internalTrafficPolicy"`*/
    public ж<@string> TrafficDistribution; /*`json:"trafficDistribution,omitempty" protobuf:"bytes,23,opt,name=trafficDistribution"`*/
}

partial struct ServicePort {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public Protocol Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,2,opt,name=protocol,casttype=Protocol"`*/
    public ж<@string> AppProtocol; /*`json:"appProtocol,omitempty" protobuf:"bytes,6,opt,name=appProtocol"`*/
    public int32 Port; /*`json:"port" protobuf:"varint,3,opt,name=port"`*/
    public intstr.IntOrString TargetPort; /*`json:"targetPort,omitempty" protobuf:"bytes,4,opt,name=targetPort"`*/
    public int32 NodePort; /*`json:"nodePort,omitempty" protobuf:"varint,5,opt,name=nodePort"`*/
}

partial struct Service {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ServiceSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ServiceStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

public static readonly @string ClusterIPNone = "None"u8;

partial struct ServiceList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Service> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ServiceAccount {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ObjectReference> Secrets; /*`json:"secrets,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,2,rep,name=secrets"`*/
    public slice<LocalObjectReference> ImagePullSecrets; /*`json:"imagePullSecrets,omitempty" protobuf:"bytes,3,rep,name=imagePullSecrets"`*/
    public ж<bool> AutomountServiceAccountToken; /*`json:"automountServiceAccountToken,omitempty" protobuf:"varint,4,opt,name=automountServiceAccountToken"`*/
}

partial struct ServiceAccountList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ServiceAccount> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Endpoints {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<EndpointSubset> Subsets; /*`json:"subsets,omitempty" protobuf:"bytes,2,rep,name=subsets"`*/
}

partial struct EndpointSubset {
    public slice<EndpointAddress> Addresses; /*`json:"addresses,omitempty" protobuf:"bytes,1,rep,name=addresses"`*/
    public slice<EndpointAddress> NotReadyAddresses; /*`json:"notReadyAddresses,omitempty" protobuf:"bytes,2,rep,name=notReadyAddresses"`*/
    public slice<EndpointPort> Ports; /*`json:"ports,omitempty" protobuf:"bytes,3,rep,name=ports"`*/
}

partial struct EndpointAddress {
    public @string IP; /*`json:"ip" protobuf:"bytes,1,opt,name=ip"`*/
    public @string Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,3,opt,name=hostname"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,4,opt,name=nodeName"`*/
    public ж<ObjectReference> TargetRef; /*`json:"targetRef,omitempty" protobuf:"bytes,2,opt,name=targetRef"`*/
}

partial struct EndpointPort {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
    public int32 Port; /*`json:"port" protobuf:"varint,2,opt,name=port"`*/
    public Protocol Protocol; /*`json:"protocol,omitempty" protobuf:"bytes,3,opt,name=protocol,casttype=Protocol"`*/
    public ж<@string> AppProtocol; /*`json:"appProtocol,omitempty" protobuf:"bytes,4,opt,name=appProtocol"`*/
}

partial struct EndpointsList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Endpoints> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct NodeSpec {
    public @string PodCIDR; /*`json:"podCIDR,omitempty" protobuf:"bytes,1,opt,name=podCIDR"`*/
    public slice<@string> PodCIDRs; /*`json:"podCIDRs,omitempty" protobuf:"bytes,7,opt,name=podCIDRs" patchStrategy:"merge"`*/
    public @string ProviderID; /*`json:"providerID,omitempty" protobuf:"bytes,3,opt,name=providerID"`*/
    public bool Unschedulable; /*`json:"unschedulable,omitempty" protobuf:"varint,4,opt,name=unschedulable"`*/
    public slice<Taint> Taints; /*`json:"taints,omitempty" protobuf:"bytes,5,opt,name=taints"`*/
    public ж<NodeConfigSource> ConfigSource; /*`json:"configSource,omitempty" protobuf:"bytes,6,opt,name=configSource"`*/
    public @string DoNotUseExternalID; /*`json:"externalID,omitempty" protobuf:"bytes,2,opt,name=externalID"`*/
    public ж<NodePodPreemptionPolicy> PodPreemptionPolicy; /*`json:"podPreemptionPolicy,omitempty" protobuf:"bytes,8,opt,name=podPreemptionPolicy"`*/
}

partial struct NodePodPreemptionPolicy {
    public slice<@string> DisableResizePreemption; /*`json:"disableResizePreemption,omitempty" protobuf:"bytes,1,rep,name=disableResizePreemption"`*/
}

partial struct NodeConfigSource {
    public ж<ConfigMapNodeConfigSource> ConfigMap; /*`json:"configMap,omitempty" protobuf:"bytes,2,opt,name=configMap"`*/
}

partial struct ConfigMapNodeConfigSource {
    public @string Namespace; /*`json:"namespace" protobuf:"bytes,1,opt,name=namespace"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,2,opt,name=name"`*/
    public types.UID UID; /*`json:"uid,omitempty" protobuf:"bytes,3,opt,name=uid"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,4,opt,name=resourceVersion"`*/
    public @string KubeletConfigKey; /*`json:"kubeletConfigKey" protobuf:"bytes,5,opt,name=kubeletConfigKey"`*/
}

partial struct DaemonEndpoint {
    public int32 Port; /*`json:"Port" protobuf:"varint,1,opt,name=Port"`*/
}

partial struct NodeDaemonEndpoints {
    public DaemonEndpoint KubeletEndpoint; /*`json:"kubeletEndpoint,omitempty" protobuf:"bytes,1,opt,name=kubeletEndpoint"`*/
}

partial struct NodeRuntimeHandlerFeatures {
    public ж<bool> RecursiveReadOnlyMounts; /*`json:"recursiveReadOnlyMounts,omitempty" protobuf:"varint,1,opt,name=recursiveReadOnlyMounts"`*/
    public ж<bool> UserNamespaces; /*`json:"userNamespaces,omitempty" protobuf:"varint,2,opt,name=userNamespaces"`*/
}

partial struct NodeRuntimeHandler {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ж<NodeRuntimeHandlerFeatures> Features; /*`json:"features,omitempty" protobuf:"bytes,2,opt,name=features"`*/
}

partial struct NodeFeatures {
    public ж<bool> SupplementalGroupsPolicy; /*`json:"supplementalGroupsPolicy,omitempty" protobuf:"varint,1,opt,name=supplementalGroupsPolicy"`*/
}

partial struct NodeSystemInfo {
    public @string MachineID; /*`json:"machineID" protobuf:"bytes,1,opt,name=machineID"`*/
    public @string SystemUUID; /*`json:"systemUUID" protobuf:"bytes,2,opt,name=systemUUID"`*/
    public @string BootID; /*`json:"bootID" protobuf:"bytes,3,opt,name=bootID"`*/
    public @string KernelVersion; /*`json:"kernelVersion" protobuf:"bytes,4,opt,name=kernelVersion"`*/
    public @string OSImage; /*`json:"osImage" protobuf:"bytes,5,opt,name=osImage"`*/
    public @string ContainerRuntimeVersion; /*`json:"containerRuntimeVersion" protobuf:"bytes,6,opt,name=containerRuntimeVersion"`*/
    public @string KubeletVersion; /*`json:"kubeletVersion" protobuf:"bytes,7,opt,name=kubeletVersion"`*/
    public @string KubeProxyVersion; /*`json:"kubeProxyVersion" protobuf:"bytes,8,opt,name=kubeProxyVersion"`*/
    public @string OperatingSystem; /*`json:"operatingSystem" protobuf:"bytes,9,opt,name=operatingSystem"`*/
    public @string Architecture; /*`json:"architecture" protobuf:"bytes,10,opt,name=architecture"`*/
    public ж<NodeSwapStatus> Swap; /*`json:"swap,omitempty" protobuf:"bytes,11,opt,name=swap"`*/
    public ж<bool> RunningInUserNamespace; /*`json:"runningInUserNamespace,omitempty" protobuf:"varint,12,opt,name=runningInUserNamespace"`*/
}

partial struct NodeSwapStatus {
    public ж<int64> Capacity; /*`json:"capacity,omitempty" protobuf:"varint,1,opt,name=capacity"`*/
}

partial struct NodeConfigStatus {
    public ж<NodeConfigSource> Assigned; /*`json:"assigned,omitempty" protobuf:"bytes,1,opt,name=assigned"`*/
    public ж<NodeConfigSource> Active; /*`json:"active,omitempty" protobuf:"bytes,2,opt,name=active"`*/
    public ж<NodeConfigSource> LastKnownGood; /*`json:"lastKnownGood,omitempty" protobuf:"bytes,3,opt,name=lastKnownGood"`*/
    public @string Error; /*`json:"error,omitempty" protobuf:"bytes,4,opt,name=error"`*/
}

partial struct NodeStatus {
    public ResourceList Capacity; /*`json:"capacity,omitempty" protobuf:"bytes,1,rep,name=capacity,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Allocatable; /*`json:"allocatable,omitempty" protobuf:"bytes,2,rep,name=allocatable,casttype=ResourceList,castkey=ResourceName"`*/
    public NodePhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,3,opt,name=phase,casttype=NodePhase"`*/
    public slice<NodeCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,4,rep,name=conditions"`*/
    public slice<NodeAddress> Addresses; /*`json:"addresses,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,5,rep,name=addresses"`*/
    public NodeDaemonEndpoints DaemonEndpoints; /*`json:"daemonEndpoints,omitempty" protobuf:"bytes,6,opt,name=daemonEndpoints"`*/
    public NodeSystemInfo NodeInfo; /*`json:"nodeInfo,omitempty" protobuf:"bytes,7,opt,name=nodeInfo"`*/
    public slice<ContainerImage> Images; /*`json:"images,omitempty" protobuf:"bytes,8,rep,name=images"`*/
    public slice<UniqueVolumeName> VolumesInUse; /*`json:"volumesInUse,omitempty" protobuf:"bytes,9,rep,name=volumesInUse"`*/
    public slice<AttachedVolume> VolumesAttached; /*`json:"volumesAttached,omitempty" protobuf:"bytes,10,rep,name=volumesAttached"`*/
    public ж<NodeConfigStatus> Config; /*`json:"config,omitempty" protobuf:"bytes,11,opt,name=config"`*/
    public slice<NodeRuntimeHandler> RuntimeHandlers; /*`json:"runtimeHandlers,omitempty" protobuf:"bytes,12,rep,name=runtimeHandlers"`*/
    public ж<NodeFeatures> Features; /*`json:"features,omitempty" protobuf:"bytes,13,rep,name=features"`*/
    public slice<@string> DeclaredFeatures; /*`json:"declaredFeatures,omitempty" protobuf:"bytes,14,rep,name=declaredFeatures"`*/
}

partial struct UniqueVolumeName /*@string*/;

partial struct AttachedVolume {
    public UniqueVolumeName Name; /*`json:"name" protobuf:"bytes,1,rep,name=name"`*/
    public @string DevicePath; /*`json:"devicePath" protobuf:"bytes,2,rep,name=devicePath"`*/
}

partial struct AvoidPods {
    public slice<PreferAvoidPodsEntry> PreferAvoidPods; /*`json:"preferAvoidPods,omitempty" protobuf:"bytes,1,rep,name=preferAvoidPods"`*/
}

partial struct PreferAvoidPodsEntry {
    public PodSignature PodSignature; /*`json:"podSignature" protobuf:"bytes,1,opt,name=podSignature"`*/
    public metav1.Time EvictionTime; /*`json:"evictionTime,omitempty" protobuf:"bytes,2,opt,name=evictionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,3,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,4,opt,name=message"`*/
}

partial struct PodSignature {
    public ж<metav1.OwnerReference> PodController; /*`json:"podController,omitempty" protobuf:"bytes,1,opt,name=podController"`*/
}

partial struct ContainerImage {
    public slice<@string> Names; /*`json:"names" protobuf:"bytes,1,rep,name=names"`*/
    public int64 SizeBytes; /*`json:"sizeBytes,omitempty" protobuf:"varint,2,opt,name=sizeBytes"`*/
}

partial struct NodePhase /*@string*/;

public static readonly NodePhase NodePending = "Pending"u8;
public static readonly NodePhase NodeRunning = "Running"u8;
public static readonly NodePhase NodeTerminated = "Terminated"u8;

partial struct NodeConditionType /*@string*/;

public static readonly NodeConditionType NodeReady = "Ready"u8;
public static readonly NodeConditionType NodeMemoryPressure = "MemoryPressure"u8;
public static readonly NodeConditionType NodeDiskPressure = "DiskPressure"u8;
public static readonly NodeConditionType NodePIDPressure = "PIDPressure"u8;
public static readonly NodeConditionType NodeNetworkUnavailable = "NetworkUnavailable"u8;
public static readonly NodeConditionType NodeGracefulNodeShutdownInProgress = "GracefulNodeShutdownInProgress"u8;
public static readonly NodeConditionType NodeDrainInProgress = "DrainInProgress"u8;
public static readonly NodeConditionType NodeDrained = "Drained"u8;
public static readonly NodeConditionType NodeMaintenancePlanned = "MaintenancePlanned"u8;
public static readonly NodeConditionType NodeMaintenanceInProgress = "MaintenanceInProgress"u8;

partial struct NodeCondition {
    public NodeConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=NodeConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastHeartbeatTime; /*`json:"lastHeartbeatTime,omitempty" protobuf:"bytes,3,opt,name=lastHeartbeatTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct NodeAddressType /*@string*/;

public static readonly NodeAddressType NodeHostName = "Hostname"u8;
public static readonly NodeAddressType NodeInternalIP = "InternalIP"u8;
public static readonly NodeAddressType NodeExternalIP = "ExternalIP"u8;
public static readonly NodeAddressType NodeInternalDNS = "InternalDNS"u8;
public static readonly NodeAddressType NodeExternalDNS = "ExternalDNS"u8;

partial struct NodeAddress {
    public NodeAddressType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=NodeAddressType"`*/
    public @string Address; /*`json:"address" protobuf:"bytes,2,opt,name=address"`*/
}

partial struct ResourceName /*@string*/;

public static readonly ResourceName ResourceCPU = "cpu"u8;
public static readonly ResourceName ResourceMemory = "memory"u8;
public static readonly ResourceName ResourceStorage = "storage"u8;
public static readonly ResourceName ResourceEphemeralStorage = "ephemeral-storage"u8;

public static readonly @string ResourceDefaultNamespacePrefix = "kubernetes.io/"u8;
public static readonly @string ResourceHugePagesPrefix = "hugepages-"u8;
public static readonly @string ResourceAttachableVolumesPrefix = "attachable-volumes-"u8;

partial struct ResourceList /*map[ResourceName, resource.Quantity]*/;

partial struct Node {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public NodeSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public NodeStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct NodeList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Node> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct FinalizerName /*@string*/;

public static readonly FinalizerName FinalizerKubernetes = "kubernetes"u8;

partial struct NamespaceSpec {
    public slice<FinalizerName> Finalizers; /*`json:"finalizers,omitempty" protobuf:"bytes,1,rep,name=finalizers,casttype=FinalizerName"`*/
}

partial struct NamespaceStatus {
    public NamespacePhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,1,opt,name=phase,casttype=NamespacePhase"`*/
    public slice<NamespaceCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,2,rep,name=conditions"`*/
}

partial struct NamespacePhase /*@string*/;

public static readonly NamespacePhase NamespaceActive = "Active"u8;
public static readonly NamespacePhase NamespaceTerminating = "Terminating"u8;

public static readonly metav1.CauseType NamespaceTerminatingCause = "NamespaceTerminating"u8;

partial struct NamespaceConditionType /*@string*/;

public static readonly NamespaceConditionType NamespaceDeletionDiscoveryFailure = "NamespaceDeletionDiscoveryFailure"u8;
public static readonly NamespaceConditionType NamespaceDeletionContentFailure = "NamespaceDeletionContentFailure"u8;
public static readonly NamespaceConditionType NamespaceDeletionGVParsingFailure = "NamespaceDeletionGroupVersionParsingFailure"u8;
public static readonly NamespaceConditionType NamespaceContentRemaining = "NamespaceContentRemaining"u8;
public static readonly NamespaceConditionType NamespaceFinalizersRemaining = "NamespaceFinalizersRemaining"u8;

partial struct NamespaceCondition {
    public NamespaceConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=NamespaceConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct Namespace {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public NamespaceSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public NamespaceStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct NamespaceList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Namespace> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Binding {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ObjectReference Target; /*`json:"target" protobuf:"bytes,2,opt,name=target"`*/
}

partial struct Preconditions {
    public ж<types.UID> UID; /*`json:"uid,omitempty" protobuf:"bytes,1,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
}

public static readonly @string LogStreamStdout = "Stdout"u8;
public static readonly @string LogStreamStderr = "Stderr"u8;
public static readonly @string LogStreamAll = "All"u8;

partial struct PodLogOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string Container; /*`json:"container,omitempty" protobuf:"bytes,1,opt,name=container"`*/
    public bool Follow; /*`json:"follow,omitempty" protobuf:"varint,2,opt,name=follow"`*/
    public bool Previous; /*`json:"previous,omitempty" protobuf:"varint,3,opt,name=previous"`*/
    public ж<int64> SinceSeconds; /*`json:"sinceSeconds,omitempty" protobuf:"varint,4,opt,name=sinceSeconds"`*/
    public ж<metav1.Time> SinceTime; /*`json:"sinceTime,omitempty" protobuf:"bytes,5,opt,name=sinceTime"`*/
    public bool Timestamps; /*`json:"timestamps,omitempty" protobuf:"varint,6,opt,name=timestamps"`*/
    public ж<int64> TailLines; /*`json:"tailLines,omitempty" protobuf:"varint,7,opt,name=tailLines"`*/
    public ж<int64> LimitBytes; /*`json:"limitBytes,omitempty" protobuf:"varint,8,opt,name=limitBytes"`*/
    public bool InsecureSkipTLSVerifyBackend; /*`json:"insecureSkipTLSVerifyBackend,omitempty" protobuf:"varint,9,opt,name=insecureSkipTLSVerifyBackend"`*/
    public ж<@string> Stream; /*`json:"stream,omitempty" protobuf:"varint,10,opt,name=stream"`*/
}

partial struct PodAttachOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public bool Stdin; /*`json:"stdin,omitempty" protobuf:"varint,1,opt,name=stdin"`*/
    public bool Stdout; /*`json:"stdout,omitempty" protobuf:"varint,2,opt,name=stdout"`*/
    public bool Stderr; /*`json:"stderr,omitempty" protobuf:"varint,3,opt,name=stderr"`*/
    public bool TTY; /*`json:"tty,omitempty" protobuf:"varint,4,opt,name=tty"`*/
    public @string Container; /*`json:"container,omitempty" protobuf:"bytes,5,opt,name=container"`*/
}

partial struct PodExecOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public bool Stdin; /*`json:"stdin,omitempty" protobuf:"varint,1,opt,name=stdin"`*/
    public bool Stdout; /*`json:"stdout,omitempty" protobuf:"varint,2,opt,name=stdout"`*/
    public bool Stderr; /*`json:"stderr,omitempty" protobuf:"varint,3,opt,name=stderr"`*/
    public bool TTY; /*`json:"tty,omitempty" protobuf:"varint,4,opt,name=tty"`*/
    public @string Container; /*`json:"container,omitempty" protobuf:"bytes,5,opt,name=container"`*/
    public slice<@string> Command; /*`json:"command" protobuf:"bytes,6,rep,name=command"`*/
}

partial struct PodPortForwardOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public slice<int32> Ports; /*`json:"ports,omitempty" protobuf:"varint,1,rep,name=ports"`*/
}

partial struct PodProxyOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
}

partial struct NodeProxyOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
}

partial struct ServiceProxyOptions {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public @string Path; /*`json:"path,omitempty" protobuf:"bytes,1,opt,name=path"`*/
}

partial struct ObjectReference {
    public @string Kind; /*`json:"kind,omitempty" protobuf:"bytes,1,opt,name=kind"`*/
    public @string Namespace; /*`json:"namespace,omitempty" protobuf:"bytes,2,opt,name=namespace"`*/
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,3,opt,name=name"`*/
    public types.UID UID; /*`json:"uid,omitempty" protobuf:"bytes,4,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,5,opt,name=apiVersion"`*/
    public @string ResourceVersion; /*`json:"resourceVersion,omitempty" protobuf:"bytes,6,opt,name=resourceVersion"`*/
    public @string FieldPath; /*`json:"fieldPath,omitempty" protobuf:"bytes,7,opt,name=fieldPath"`*/
}

partial struct LocalObjectReference {
    public @string Name; /*`json:"name,omitempty" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct TypedLocalObjectReference {
    public ж<@string> APIGroup; /*`json:"apiGroup" protobuf:"bytes,1,opt,name=apiGroup"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
}

partial struct SerializedReference {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    public ObjectReference Reference; /*`json:"reference,omitempty" protobuf:"bytes,1,opt,name=reference"`*/
}

partial struct EventSource {
    public @string Component; /*`json:"component,omitempty" protobuf:"bytes,1,opt,name=component"`*/
    public @string Host; /*`json:"host,omitempty" protobuf:"bytes,2,opt,name=host"`*/
}

public static readonly @string EventTypeNormal = "Normal"u8;
public static readonly @string EventTypeWarning = "Warning"u8;

partial struct Event {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata" protobuf:"bytes,1,opt,name=metadata"`*/
    public ObjectReference InvolvedObject; /*`json:"involvedObject" protobuf:"bytes,2,opt,name=involvedObject"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,3,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,4,opt,name=message"`*/
    public EventSource Source; /*`json:"source,omitempty" protobuf:"bytes,5,opt,name=source"`*/
    public metav1.Time FirstTimestamp; /*`json:"firstTimestamp,omitempty" protobuf:"bytes,6,opt,name=firstTimestamp"`*/
    public metav1.Time LastTimestamp; /*`json:"lastTimestamp,omitempty" protobuf:"bytes,7,opt,name=lastTimestamp"`*/
    public int32 Count; /*`json:"count,omitempty" protobuf:"varint,8,opt,name=count"`*/
    public @string Type; /*`json:"type,omitempty" protobuf:"bytes,9,opt,name=type"`*/
    public metav1.MicroTime EventTime; /*`json:"eventTime,omitempty" protobuf:"bytes,10,opt,name=eventTime"`*/
    public ж<EventSeries> Series; /*`json:"series,omitempty" protobuf:"bytes,11,opt,name=series"`*/
    public @string Action; /*`json:"action,omitempty" protobuf:"bytes,12,opt,name=action"`*/
    public ж<ObjectReference> Related; /*`json:"related,omitempty" protobuf:"bytes,13,opt,name=related"`*/
    public @string ReportingController; /*`json:"reportingComponent" protobuf:"bytes,14,opt,name=reportingComponent"`*/
    public @string ReportingInstance; /*`json:"reportingInstance" protobuf:"bytes,15,opt,name=reportingInstance"`*/
}

partial struct EventSeries {
    public int32 Count; /*`json:"count,omitempty" protobuf:"varint,1,name=count"`*/
    public metav1.MicroTime LastObservedTime; /*`json:"lastObservedTime,omitempty" protobuf:"bytes,2,name=lastObservedTime"`*/
}

partial struct EventList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Event> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct List /*global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.List*/;

// Go method set entry for 'List.GetContinue()', which List promotes from an embedded field; List is defined over it.
internal static @string GetContinue⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.GetContinue();

// Go method set entry for 'List.GetListMeta()', which List promotes from an embedded field; List is defined over it.
internal static metav1.ListInterface GetListMeta⁔(/*this*/ ж<List> Ꮡrecvᴛ) => Ꮡrecvᴛ.Reinterpret<List, metav1.List>().of(metav1.List.ᏑListMeta).GetListMeta();

// Go method set entry for 'List.GetObjectKind()', which List promotes from an embedded field; List is defined over it.
internal static schema.ObjectKind GetObjectKind⁔(/*this*/ ж<List> Ꮡrecvᴛ) => Ꮡrecvᴛ.Reinterpret<List, metav1.List>().of(metav1.List.ᏑTypeMeta).GetObjectKind();

// Go method set entry for 'List.GetRemainingItemCount()', which List promotes from an embedded field; List is defined over it.
internal static ж<int64> GetRemainingItemCount⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.GetRemainingItemCount();

// Go method set entry for 'List.GetResourceVersion()', which List promotes from an embedded field; List is defined over it.
internal static @string GetResourceVersion⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.GetResourceVersion();

// Go method set entry for 'List.GetSelfLink()', which List promotes from an embedded field; List is defined over it.
internal static @string GetSelfLink⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.GetSelfLink();

// Go method set entry for 'List.GetShardInfo()', which List promotes from an embedded field; List is defined over it.
internal static ж<metav1.ShardInfo> GetShardInfo⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.GetShardInfo();

// Go method set entry for 'List.GroupVersionKind()', which List promotes from an embedded field; List is defined over it.
internal static schema.GroupVersionKind GroupVersionKind⁔(/*this*/ ref List recvᴛ) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).TypeMeta.GroupVersionKind();

// Go method set entry for 'List.SetContinue()', which List promotes from an embedded field; List is defined over it.
internal static void SetContinue⁔(/*this*/ ref List recvᴛ, @string c) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.SetContinue(c);

// Go method set entry for 'List.SetGroupVersionKind()', which List promotes from an embedded field; List is defined over it.
internal static void SetGroupVersionKind⁔(/*this*/ ref List recvᴛ, schema.GroupVersionKind gvk) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).TypeMeta.SetGroupVersionKind(gvk);

// Go method set entry for 'List.SetRemainingItemCount()', which List promotes from an embedded field; List is defined over it.
internal static void SetRemainingItemCount⁔(/*this*/ ref List recvᴛ, ж<int64> c) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.SetRemainingItemCount(c);

// Go method set entry for 'List.SetResourceVersion()', which List promotes from an embedded field; List is defined over it.
internal static void SetResourceVersion⁔(/*this*/ ref List recvᴛ, @string version) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.SetResourceVersion(version);

// Go method set entry for 'List.SetSelfLink()', which List promotes from an embedded field; List is defined over it.
internal static void SetSelfLink⁔(/*this*/ ref List recvᴛ, @string selfLink) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.SetSelfLink(selfLink);

// Go method set entry for 'List.SetShardInfo()', which List promotes from an embedded field; List is defined over it.
internal static void SetShardInfo⁔(/*this*/ ref List recvᴛ, ж<metav1.ShardInfo> s) => global::System.Runtime.CompilerServices.Unsafe.As<List, metav1.List>(ref recvᴛ).ListMeta.SetShardInfo(s);

partial struct LimitType /*@string*/;

public static readonly LimitType LimitTypePod = "Pod"u8;
public static readonly LimitType LimitTypeContainer = "Container"u8;
public static readonly LimitType LimitTypePersistentVolumeClaim = "PersistentVolumeClaim"u8;

partial struct LimitRangeItem {
    public LimitType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=LimitType"`*/
    public ResourceList Max; /*`json:"max,omitempty" protobuf:"bytes,2,rep,name=max,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Min; /*`json:"min,omitempty" protobuf:"bytes,3,rep,name=min,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Default; /*`json:"default,omitempty" protobuf:"bytes,4,rep,name=default,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList DefaultRequest; /*`json:"defaultRequest,omitempty" protobuf:"bytes,5,rep,name=defaultRequest,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList MaxLimitRequestRatio; /*`json:"maxLimitRequestRatio,omitempty" protobuf:"bytes,6,rep,name=maxLimitRequestRatio,casttype=ResourceList,castkey=ResourceName"`*/
}

partial struct LimitRangeSpec {
    public slice<LimitRangeItem> Limits; /*`json:"limits" protobuf:"bytes,1,rep,name=limits"`*/
}

partial struct LimitRange {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public LimitRangeSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct LimitRangeList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<LimitRange> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

public static readonly ResourceName ResourcePods = "pods"u8;
public static readonly ResourceName ResourceServices = "services"u8;
public static readonly ResourceName ResourceReplicationControllers = "replicationcontrollers"u8;
public static readonly ResourceName ResourceQuotas = "resourcequotas"u8;
public static readonly ResourceName ResourceSecrets = "secrets"u8;
public static readonly ResourceName ResourceConfigMaps = "configmaps"u8;
public static readonly ResourceName ResourcePersistentVolumeClaims = "persistentvolumeclaims"u8;
public static readonly ResourceName ResourceServicesNodePorts = "services.nodeports"u8;
public static readonly ResourceName ResourceServicesLoadBalancers = "services.loadbalancers"u8;
public static readonly ResourceName ResourceRequestsCPU = "requests.cpu"u8;
public static readonly ResourceName ResourceRequestsMemory = "requests.memory"u8;
public static readonly ResourceName ResourceRequestsStorage = "requests.storage"u8;
public static readonly ResourceName ResourceRequestsEphemeralStorage = "requests.ephemeral-storage"u8;
public static readonly ResourceName ResourceLimitsCPU = "limits.cpu"u8;
public static readonly ResourceName ResourceLimitsMemory = "limits.memory"u8;
public static readonly ResourceName ResourceLimitsEphemeralStorage = "limits.ephemeral-storage"u8;
public static readonly @string ResourceClaimsPerClass = ".deviceclass.resource.k8s.io/devices"u8;
public static readonly @string ResourceImplicitExtendedClaimsPerClass = "requests.deviceclass.resource.kubernetes.io/"u8;

public static readonly @string ResourceRequestsHugePagesPrefix = "requests.hugepages-"u8;
public static readonly @string DefaultResourceRequestsPrefix = "requests."u8;

partial struct ResourceQuotaScope /*@string*/;

public static readonly ResourceQuotaScope ResourceQuotaScopeTerminating = "Terminating"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopeNotTerminating = "NotTerminating"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopeBestEffort = "BestEffort"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopeNotBestEffort = "NotBestEffort"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopePriorityClass = "PriorityClass"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopeCrossNamespacePodAffinity = "CrossNamespacePodAffinity"u8;
public static readonly ResourceQuotaScope ResourceQuotaScopeVolumeAttributesClass = "VolumeAttributesClass"u8;

partial struct ResourceQuotaSpec {
    public ResourceList Hard; /*`json:"hard,omitempty" protobuf:"bytes,1,rep,name=hard,casttype=ResourceList,castkey=ResourceName"`*/
    public slice<ResourceQuotaScope> Scopes; /*`json:"scopes,omitempty" protobuf:"bytes,2,rep,name=scopes,casttype=ResourceQuotaScope"`*/
    public ж<ScopeSelector> ScopeSelector; /*`json:"scopeSelector,omitempty" protobuf:"bytes,3,opt,name=scopeSelector"`*/
}

partial struct ScopeSelector {
    public slice<ScopedResourceSelectorRequirement> MatchExpressions; /*`json:"matchExpressions,omitempty" protobuf:"bytes,1,rep,name=matchExpressions"`*/
}

partial struct ScopedResourceSelectorRequirement {
    public ResourceQuotaScope ScopeName; /*`json:"scopeName" protobuf:"bytes,1,opt,name=scopeName"`*/
    public ScopeSelectorOperator Operator; /*`json:"operator" protobuf:"bytes,2,opt,name=operator,casttype=ScopedResourceSelectorOperator"`*/
    public slice<@string> Values; /*`json:"values,omitempty" protobuf:"bytes,3,rep,name=values"`*/
}

partial struct ScopeSelectorOperator /*@string*/;

public static readonly ScopeSelectorOperator ScopeSelectorOpIn = "In"u8;
public static readonly ScopeSelectorOperator ScopeSelectorOpNotIn = "NotIn"u8;
public static readonly ScopeSelectorOperator ScopeSelectorOpExists = "Exists"u8;
public static readonly ScopeSelectorOperator ScopeSelectorOpDoesNotExist = "DoesNotExist"u8;

partial struct ResourceQuotaStatus {
    public ResourceList Hard; /*`json:"hard,omitempty" protobuf:"bytes,1,rep,name=hard,casttype=ResourceList,castkey=ResourceName"`*/
    public ResourceList Used; /*`json:"used,omitempty" protobuf:"bytes,2,rep,name=used,casttype=ResourceList,castkey=ResourceName"`*/
}

partial struct ResourceQuota {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ResourceQuotaSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ResourceQuotaStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ResourceQuotaList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ResourceQuota> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Secret {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ж<bool> Immutable; /*`json:"immutable,omitempty" protobuf:"varint,5,opt,name=immutable"`*/
    public map<@string, slice<byte>> Data; /*`json:"data,omitempty" protobuf:"bytes,2,rep,name=data"`*/
    public map<@string, @string> StringData; /*`json:"stringData,omitempty" protobuf:"bytes,4,rep,name=stringData"`*/
    public SecretType Type; /*`json:"type,omitempty" protobuf:"bytes,3,opt,name=type,casttype=SecretType"`*/
}

public static UntypedInt MaxSecretSize => /* 1 * 1024 * 1024 */ 1048576;

partial struct SecretType /*@string*/;

public static readonly SecretType SecretTypeOpaque = "Opaque"u8;
public static readonly SecretType SecretTypeServiceAccountToken = "kubernetes.io/service-account-token"u8;
public static readonly @string ServiceAccountNameKey = "kubernetes.io/service-account.name"u8;
public static readonly @string ServiceAccountUIDKey = "kubernetes.io/service-account.uid"u8;
public static readonly @string ServiceAccountTokenKey = "token"u8;
public static readonly @string ServiceAccountKubeconfigKey = "kubernetes.kubeconfig"u8;
public static readonly @string ServiceAccountRootCAKey = "ca.crt"u8;
public static readonly @string ServiceAccountNamespaceKey = "namespace"u8;
public static readonly SecretType SecretTypeDockercfg = "kubernetes.io/dockercfg"u8;
public static readonly @string DockerConfigKey = ".dockercfg"u8;
public static readonly SecretType SecretTypeDockerConfigJson = "kubernetes.io/dockerconfigjson"u8;
public static readonly @string DockerConfigJsonKey = ".dockerconfigjson"u8;
public static readonly SecretType SecretTypeBasicAuth = "kubernetes.io/basic-auth"u8;
public static readonly @string BasicAuthUsernameKey = "username"u8;
public static readonly @string BasicAuthPasswordKey = "password"u8;
public static readonly SecretType SecretTypeSSHAuth = "kubernetes.io/ssh-auth"u8;
public static readonly @string SSHAuthPrivateKey = "ssh-privatekey"u8;
public static readonly SecretType SecretTypeTLS = "kubernetes.io/tls"u8;
public static readonly @string TLSCertKey = "tls.crt"u8;
public static readonly @string TLSPrivateKeyKey = "tls.key"u8;
public static readonly SecretType SecretTypeBootstrapToken = "bootstrap.kubernetes.io/token"u8;

partial struct SecretList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Secret> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ConfigMap {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ж<bool> Immutable; /*`json:"immutable,omitempty" protobuf:"varint,4,opt,name=immutable"`*/
    public map<@string, @string> Data; /*`json:"data,omitempty" protobuf:"bytes,2,rep,name=data"`*/
    public map<@string, slice<byte>> BinaryData; /*`json:"binaryData,omitempty" protobuf:"bytes,3,rep,name=binaryData"`*/
}

partial struct ConfigMapList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ConfigMap> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ComponentConditionType /*@string*/;

public static readonly ComponentConditionType ComponentHealthy = "Healthy"u8;

partial struct ComponentCondition {
    public ComponentConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=ComponentConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public @string Error; /*`json:"error,omitempty" protobuf:"bytes,4,opt,name=error"`*/
}

partial struct ComponentStatus {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ComponentCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,2,rep,name=conditions"`*/
}

partial struct ComponentStatusList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ComponentStatus> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct DownwardAPIVolumeSource {
    public slice<DownwardAPIVolumeFile> Items; /*`json:"items,omitempty" protobuf:"bytes,1,rep,name=items"`*/
    public ж<int32> DefaultMode; /*`json:"defaultMode,omitempty" protobuf:"varint,2,opt,name=defaultMode"`*/
    public ж<int64> DefaultUser; /*`json:"defaultUser,omitempty" protobuf:"varint,3,opt,name=defaultUser"`*/
}

public const int32 DownwardAPIVolumeSourceDefaultMode = /* 0644 */ 420;

partial struct DownwardAPIVolumeFile {
    public @string Path; /*`json:"path" protobuf:"bytes,1,opt,name=path"`*/
    public ж<ObjectFieldSelector> FieldRef; /*`json:"fieldRef,omitempty" protobuf:"bytes,2,opt,name=fieldRef"`*/
    public ж<ResourceFieldSelector> ResourceFieldRef; /*`json:"resourceFieldRef,omitempty" protobuf:"bytes,3,opt,name=resourceFieldRef"`*/
    public ж<int32> Mode; /*`json:"mode,omitempty" protobuf:"varint,4,opt,name=mode"`*/
    public ж<int64> User; /*`json:"user,omitempty" protobuf:"varint,5,opt,name=user"`*/
}

partial struct DownwardAPIProjection {
    public slice<DownwardAPIVolumeFile> Items; /*`json:"items,omitempty" protobuf:"bytes,1,rep,name=items"`*/
}

partial struct SecurityContext {
    public ж<Capabilities> Capabilities; /*`json:"capabilities,omitempty" protobuf:"bytes,1,opt,name=capabilities"`*/
    public ж<bool> Privileged; /*`json:"privileged,omitempty" protobuf:"varint,2,opt,name=privileged"`*/
    public ж<SELinuxOptions> SELinuxOptions; /*`json:"seLinuxOptions,omitempty" protobuf:"bytes,3,opt,name=seLinuxOptions"`*/
    public ж<WindowsSecurityContextOptions> WindowsOptions; /*`json:"windowsOptions,omitempty" protobuf:"bytes,10,opt,name=windowsOptions"`*/
    public ж<int64> RunAsUser; /*`json:"runAsUser,omitempty" protobuf:"varint,4,opt,name=runAsUser"`*/
    public ж<int64> RunAsGroup; /*`json:"runAsGroup,omitempty" protobuf:"varint,8,opt,name=runAsGroup"`*/
    public ж<bool> RunAsNonRoot; /*`json:"runAsNonRoot,omitempty" protobuf:"varint,5,opt,name=runAsNonRoot"`*/
    public ж<bool> ReadOnlyRootFilesystem; /*`json:"readOnlyRootFilesystem,omitempty" protobuf:"varint,6,opt,name=readOnlyRootFilesystem"`*/
    public ж<bool> AllowPrivilegeEscalation; /*`json:"allowPrivilegeEscalation,omitempty" protobuf:"varint,7,opt,name=allowPrivilegeEscalation"`*/
    public ж<ProcMountType> ProcMount; /*`json:"procMount,omitempty" protobuf:"bytes,9,opt,name=procMount"`*/
    public ж<SeccompProfile> SeccompProfile; /*`json:"seccompProfile,omitempty" protobuf:"bytes,11,opt,name=seccompProfile"`*/
    public ж<AppArmorProfile> AppArmorProfile; /*`json:"appArmorProfile,omitempty" protobuf:"bytes,12,opt,name=appArmorProfile"`*/
}

partial struct ProcMountType /*@string*/;

public static readonly ProcMountType DefaultProcMount = "Default"u8;
public static readonly ProcMountType UnmaskedProcMount = "Unmasked"u8;

partial struct SELinuxOptions {
    public @string User; /*`json:"user,omitempty" protobuf:"bytes,1,opt,name=user"`*/
    public @string Role; /*`json:"role,omitempty" protobuf:"bytes,2,opt,name=role"`*/
    public @string Type; /*`json:"type,omitempty" protobuf:"bytes,3,opt,name=type"`*/
    public @string Level; /*`json:"level,omitempty" protobuf:"bytes,4,opt,name=level"`*/
}

partial struct WindowsSecurityContextOptions {
    public ж<@string> GMSACredentialSpecName; /*`json:"gmsaCredentialSpecName,omitempty" protobuf:"bytes,1,opt,name=gmsaCredentialSpecName"`*/
    public ж<@string> GMSACredentialSpec; /*`json:"gmsaCredentialSpec,omitempty" protobuf:"bytes,2,opt,name=gmsaCredentialSpec"`*/
    public ж<@string> RunAsUserName; /*`json:"runAsUserName,omitempty" protobuf:"bytes,3,opt,name=runAsUserName"`*/
    public ж<bool> HostProcess; /*`json:"hostProcess,omitempty" protobuf:"bytes,4,opt,name=hostProcess"`*/
}

partial struct RangeAllocation {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public @string Range; /*`json:"range" protobuf:"bytes,2,opt,name=range"`*/
    public slice<byte> Data; /*`json:"data" protobuf:"bytes,3,opt,name=data"`*/
}

public static readonly @string DefaultSchedulerName = "default-scheduler"u8;
public const int32 DefaultHardPodAffinitySymmetricWeight = 1;

partial struct Sysctl {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public @string Value; /*`json:"value" protobuf:"bytes,2,opt,name=value"`*/
}

public static readonly @string ExecStdinParam = "input"u8;
public static readonly @string ExecStdoutParam = "output"u8;
public static readonly @string ExecStderrParam = "error"u8;
public static readonly @string ExecTTYParam = "tty"u8;
public static readonly @string ExecCommandParam = "command"u8;
public static readonly @string StreamType = "streamType"u8;
public static readonly @string StreamTypeStdin = "stdin"u8;
public static readonly @string StreamTypeStdout = "stdout"u8;
public static readonly @string StreamTypeStderr = "stderr"u8;
public static readonly @string StreamTypeData = "data"u8;
public static readonly @string StreamTypeError = "error"u8;
public static readonly @string StreamTypeResize = "resize"u8;
public static readonly @string PortHeader = "port"u8;
public static readonly @string PortForwardRequestIDHeader = "requestID"u8;

public static readonly @string MixedProtocolNotSupported = "MixedProtocolNotSupported"u8;

partial struct PortStatus {
    public int32 Port; /*`json:"port" protobuf:"varint,1,opt,name=port"`*/
    public Protocol Protocol; /*`json:"protocol" protobuf:"bytes,2,opt,name=protocol,casttype=Protocol"`*/
    public ж<@string> Error; /*`json:"error,omitempty" protobuf:"bytes,3,opt,name=error"`*/
}

partial struct LoadBalancerIPMode /*@string*/;

public static readonly LoadBalancerIPMode LoadBalancerIPModeVIP = "VIP"u8;
public static readonly LoadBalancerIPMode LoadBalancerIPModeProxy = "Proxy"u8;

partial struct ImageVolumeSource {
    public @string Reference; /*`json:"reference,omitempty" protobuf:"bytes,1,opt,name=reference"`*/
    public PullPolicy PullPolicy; /*`json:"pullPolicy,omitempty" protobuf:"bytes,2,opt,name=pullPolicy,casttype=PullPolicy"`*/
}

partial struct NodeAllocatableResourceClaimStatus {
    public @string ResourceClaimName; /*`json:"resourceClaimName" protobuf:"bytes,1,opt,name=resourceClaimName"`*/
    public slice<@string> Containers; /*`json:"containers,omitempty" protobuf:"bytes,2,rep,name=containers"`*/
    public slice<NodeAllocatableMappedResources> Mapping; /*`json:"mapping,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,4,rep,name=mapping"`*/
    public slice<NodeAllocatableOverheadResources> Overhead; /*`json:"overhead,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,5,rep,name=overhead"`*/
}

partial struct NodeAllocatableMappedResources {
    public ResourceName Name; /*`json:"name" protobuf:"bytes,1,opt,name=name,casttype=ResourceName"`*/
    public ж<resource.Quantity> Quantity; /*`json:"quantity" protobuf:"bytes,2,opt,name=quantity"`*/
}

partial struct NodeAllocatableOverheadResources {
    public ResourceName Name; /*`json:"name" protobuf:"bytes,1,opt,name=name,casttype=ResourceName"`*/
    public ж<resource.Quantity> PerPod; /*`json:"perPod,omitempty" protobuf:"bytes,2,opt,name=perPod"`*/
    public ж<resource.Quantity> PerContainer; /*`json:"perContainer,omitempty" protobuf:"bytes,3,opt,name=perContainer"`*/
}

} // end v1_package
