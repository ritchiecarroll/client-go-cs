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

namespace go.k8s.io.client_go.applyconfigurations.core;

partial class v1_package {

partial struct VolumeSourceApplyConfiguration {
    public ж<HostPathVolumeSourceApplyConfiguration> HostPath; /*`json:"hostPath,omitempty"`*/
    public ж<EmptyDirVolumeSourceApplyConfiguration> EmptyDir; /*`json:"emptyDir,omitempty"`*/
    public ж<GCEPersistentDiskVolumeSourceApplyConfiguration> GCEPersistentDisk; /*`json:"gcePersistentDisk,omitempty"`*/
    public ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> AWSElasticBlockStore; /*`json:"awsElasticBlockStore,omitempty"`*/
    public ж<GitRepoVolumeSourceApplyConfiguration> GitRepo; /*`json:"gitRepo,omitempty"`*/
    public ж<SecretVolumeSourceApplyConfiguration> Secret; /*`json:"secret,omitempty"`*/
    public ж<NFSVolumeSourceApplyConfiguration> NFS; /*`json:"nfs,omitempty"`*/
    public ж<ISCSIVolumeSourceApplyConfiguration> ISCSI; /*`json:"iscsi,omitempty"`*/
    public ж<GlusterfsVolumeSourceApplyConfiguration> Glusterfs; /*`json:"glusterfs,omitempty"`*/
    public ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> PersistentVolumeClaim; /*`json:"persistentVolumeClaim,omitempty"`*/
    public ж<RBDVolumeSourceApplyConfiguration> RBD; /*`json:"rbd,omitempty"`*/
    public ж<FlexVolumeSourceApplyConfiguration> FlexVolume; /*`json:"flexVolume,omitempty"`*/
    public ж<CinderVolumeSourceApplyConfiguration> Cinder; /*`json:"cinder,omitempty"`*/
    public ж<CephFSVolumeSourceApplyConfiguration> CephFS; /*`json:"cephfs,omitempty"`*/
    public ж<FlockerVolumeSourceApplyConfiguration> Flocker; /*`json:"flocker,omitempty"`*/
    public ж<DownwardAPIVolumeSourceApplyConfiguration> DownwardAPI; /*`json:"downwardAPI,omitempty"`*/
    public ж<FCVolumeSourceApplyConfiguration> FC; /*`json:"fc,omitempty"`*/
    public ж<AzureFileVolumeSourceApplyConfiguration> AzureFile; /*`json:"azureFile,omitempty"`*/
    public ж<ConfigMapVolumeSourceApplyConfiguration> ConfigMap; /*`json:"configMap,omitempty"`*/
    public ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> VsphereVolume; /*`json:"vsphereVolume,omitempty"`*/
    public ж<QuobyteVolumeSourceApplyConfiguration> Quobyte; /*`json:"quobyte,omitempty"`*/
    public ж<AzureDiskVolumeSourceApplyConfiguration> AzureDisk; /*`json:"azureDisk,omitempty"`*/
    public ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> PhotonPersistentDisk; /*`json:"photonPersistentDisk,omitempty"`*/
    public ж<ProjectedVolumeSourceApplyConfiguration> Projected; /*`json:"projected,omitempty"`*/
    public ж<PortworxVolumeSourceApplyConfiguration> PortworxVolume; /*`json:"portworxVolume,omitempty"`*/
    public ж<ScaleIOVolumeSourceApplyConfiguration> ScaleIO; /*`json:"scaleIO,omitempty"`*/
    public ж<StorageOSVolumeSourceApplyConfiguration> StorageOS; /*`json:"storageos,omitempty"`*/
    public ж<CSIVolumeSourceApplyConfiguration> CSI; /*`json:"csi,omitempty"`*/
    public ж<EphemeralVolumeSourceApplyConfiguration> Ephemeral; /*`json:"ephemeral,omitempty"`*/
    public ж<ImageVolumeSourceApplyConfiguration> Image; /*`json:"image,omitempty"`*/
}

public static ж<VolumeSourceApplyConfiguration> VolumeSource() {
    return Ꮡ(new VolumeSourceApplyConfiguration());
}

internal static ж<VolumeSourceApplyConfiguration> WithHostPath⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.HostPath = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithEmptyDir⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<EmptyDirVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.EmptyDir = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithGCEPersistentDisk⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.GCEPersistentDisk = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithAWSElasticBlockStore⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AWSElasticBlockStore = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithGitRepo⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GitRepoVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.GitRepo = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithSecret⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<SecretVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Secret = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithNFS⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NFS = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithISCSI⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ISCSIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ISCSI = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithGlusterfs⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<GlusterfsVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Glusterfs = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithPersistentVolumeClaim⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeClaim = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithRBD⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<RBDVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.RBD = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithFlexVolume⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FlexVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FlexVolume = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithCinder⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CinderVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Cinder = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithCephFS⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CephFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.CephFS = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithFlocker⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Flocker = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithDownwardAPI⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<DownwardAPIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DownwardAPI = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithFC⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FC = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithAzureFile⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AzureFileVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AzureFile = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithConfigMap⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ConfigMapVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ConfigMap = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithVsphereVolume⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VsphereVolume = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithQuobyte⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Quobyte = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithAzureDisk⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AzureDisk = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithPhotonPersistentDisk⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PhotonPersistentDisk = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithProjected⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ProjectedVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Projected = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithPortworxVolume⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PortworxVolume = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithScaleIO⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ScaleIOVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ScaleIO = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithStorageOS⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<StorageOSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.StorageOS = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithCSI⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<CSIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.CSI = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithEphemeral⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<EphemeralVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Ephemeral = value;
    return Ꮡb;
}

internal static ж<VolumeSourceApplyConfiguration> WithImage⁔(/*this*/ ж<VolumeSourceApplyConfiguration> Ꮡb, ж<ImageVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Image = value;
    return Ꮡb;
}

} // end v1_package
