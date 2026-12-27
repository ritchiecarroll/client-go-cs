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

partial struct VolumeApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    /*embed*/ public VolumeSourceApplyConfiguration VolumeSourceApplyConfiguration; /*`json:""`*/
}

public static ж<VolumeApplyConfiguration> Volume() {
    return Ꮡ(new VolumeApplyConfiguration());
}

internal static ж<VolumeApplyConfiguration> WithName⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithHostPath⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.HostPath = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithEmptyDir⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<EmptyDirVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.EmptyDir = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithGCEPersistentDisk⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.GCEPersistentDisk = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithAWSElasticBlockStore⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.AWSElasticBlockStore = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithGitRepo⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<GitRepoVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.GitRepo = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithSecret⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<SecretVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Secret = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithNFS⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.NFS = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithISCSI⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<ISCSIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.ISCSI = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithGlusterfs⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<GlusterfsVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Glusterfs = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithPersistentVolumeClaim⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<PersistentVolumeClaimVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.PersistentVolumeClaim = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithRBD⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<RBDVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.RBD = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithFlexVolume⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<FlexVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.FlexVolume = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithCinder⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<CinderVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Cinder = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithCephFS⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<CephFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.CephFS = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithFlocker⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Flocker = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithDownwardAPI⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<DownwardAPIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.DownwardAPI = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithFC⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.FC = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithAzureFile⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<AzureFileVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.AzureFile = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithConfigMap⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<ConfigMapVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.ConfigMap = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithVsphereVolume⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.VsphereVolume = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithQuobyte⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Quobyte = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithAzureDisk⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.AzureDisk = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithPhotonPersistentDisk⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.PhotonPersistentDisk = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithProjected⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<ProjectedVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Projected = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithPortworxVolume⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.PortworxVolume = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithScaleIO⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<ScaleIOVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.ScaleIO = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithStorageOS⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<StorageOSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.StorageOS = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithCSI⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<CSIVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.CSI = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithEphemeral⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<EphemeralVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Ephemeral = value;
    return Ꮡb;
}

internal static ж<VolumeApplyConfiguration> WithImage⁔(/*this*/ ж<VolumeApplyConfiguration> Ꮡb, ж<ImageVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.VolumeSourceApplyConfiguration.Image = value;
    return Ꮡb;
}

} // end v1_package
