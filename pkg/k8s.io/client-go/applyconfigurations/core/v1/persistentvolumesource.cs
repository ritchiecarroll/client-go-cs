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

partial struct PersistentVolumeSourceApplyConfiguration {
    public ж<GCEPersistentDiskVolumeSourceApplyConfiguration> GCEPersistentDisk; /*`json:"gcePersistentDisk,omitempty"`*/
    public ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> AWSElasticBlockStore; /*`json:"awsElasticBlockStore,omitempty"`*/
    public ж<HostPathVolumeSourceApplyConfiguration> HostPath; /*`json:"hostPath,omitempty"`*/
    public ж<GlusterfsPersistentVolumeSourceApplyConfiguration> Glusterfs; /*`json:"glusterfs,omitempty"`*/
    public ж<NFSVolumeSourceApplyConfiguration> NFS; /*`json:"nfs,omitempty"`*/
    public ж<RBDPersistentVolumeSourceApplyConfiguration> RBD; /*`json:"rbd,omitempty"`*/
    public ж<ISCSIPersistentVolumeSourceApplyConfiguration> ISCSI; /*`json:"iscsi,omitempty"`*/
    public ж<CinderPersistentVolumeSourceApplyConfiguration> Cinder; /*`json:"cinder,omitempty"`*/
    public ж<CephFSPersistentVolumeSourceApplyConfiguration> CephFS; /*`json:"cephfs,omitempty"`*/
    public ж<FCVolumeSourceApplyConfiguration> FC; /*`json:"fc,omitempty"`*/
    public ж<FlockerVolumeSourceApplyConfiguration> Flocker; /*`json:"flocker,omitempty"`*/
    public ж<FlexPersistentVolumeSourceApplyConfiguration> FlexVolume; /*`json:"flexVolume,omitempty"`*/
    public ж<AzureFilePersistentVolumeSourceApplyConfiguration> AzureFile; /*`json:"azureFile,omitempty"`*/
    public ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> VsphereVolume; /*`json:"vsphereVolume,omitempty"`*/
    public ж<QuobyteVolumeSourceApplyConfiguration> Quobyte; /*`json:"quobyte,omitempty"`*/
    public ж<AzureDiskVolumeSourceApplyConfiguration> AzureDisk; /*`json:"azureDisk,omitempty"`*/
    public ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> PhotonPersistentDisk; /*`json:"photonPersistentDisk,omitempty"`*/
    public ж<PortworxVolumeSourceApplyConfiguration> PortworxVolume; /*`json:"portworxVolume,omitempty"`*/
    public ж<ScaleIOPersistentVolumeSourceApplyConfiguration> ScaleIO; /*`json:"scaleIO,omitempty"`*/
    public ж<LocalVolumeSourceApplyConfiguration> Local; /*`json:"local,omitempty"`*/
    public ж<StorageOSPersistentVolumeSourceApplyConfiguration> StorageOS; /*`json:"storageos,omitempty"`*/
    public ж<CSIPersistentVolumeSourceApplyConfiguration> CSI; /*`json:"csi,omitempty"`*/
}

public static ж<PersistentVolumeSourceApplyConfiguration> PersistentVolumeSource() {
    return Ꮡ(new PersistentVolumeSourceApplyConfiguration());
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithGCEPersistentDisk⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.GCEPersistentDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithAWSElasticBlockStore⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AWSElasticBlockStore = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithHostPath⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.HostPath = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithGlusterfs⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<GlusterfsPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Glusterfs = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithNFS⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NFS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithRBD⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<RBDPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.RBD = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithISCSI⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<ISCSIPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ISCSI = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithCinder⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CinderPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Cinder = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithCephFS⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CephFSPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.CephFS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithFC⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FC = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithFlocker⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Flocker = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithFlexVolume⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<FlexPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.FlexVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithAzureFile⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AzureFilePersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AzureFile = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithVsphereVolume⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VsphereVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithQuobyte⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Quobyte = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithAzureDisk⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.AzureDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithPhotonPersistentDisk⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PhotonPersistentDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithPortworxVolume⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PortworxVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithScaleIO⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<ScaleIOPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ScaleIO = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithLocal⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<LocalVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Local = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithStorageOS⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<StorageOSPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.StorageOS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSourceApplyConfiguration> WithCSI⁔(/*this*/ ж<PersistentVolumeSourceApplyConfiguration> Ꮡb, ж<CSIPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.CSI = value;
    return Ꮡb;
}

} // end v1_package
