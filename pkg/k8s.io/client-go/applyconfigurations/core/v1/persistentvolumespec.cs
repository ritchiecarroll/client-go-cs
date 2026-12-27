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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸstring = variadic<@string>;
using ꓸꓸꓸv1ꓸPersistentVolumeAccessMode = variadic<global::go.k8s.io.api.core.v1_package.PersistentVolumeAccessMode>;

partial class v1_package {

partial struct PersistentVolumeSpecApplyConfiguration {
    public ж<corev1.ResourceList> Capacity; /*`json:"capacity,omitempty"`*/
    /*embed*/ public PersistentVolumeSourceApplyConfiguration PersistentVolumeSourceApplyConfiguration; /*`json:""`*/
    public slice<corev1.PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty"`*/
    public ж<ObjectReferenceApplyConfiguration> ClaimRef; /*`json:"claimRef,omitempty"`*/
    public ж<corev1.PersistentVolumeReclaimPolicy> PersistentVolumeReclaimPolicy; /*`json:"persistentVolumeReclaimPolicy,omitempty"`*/
    public ж<@string> StorageClassName; /*`json:"storageClassName,omitempty"`*/
    public slice<@string> MountOptions; /*`json:"mountOptions,omitempty"`*/
    public ж<corev1.PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty"`*/
    public ж<VolumeNodeAffinityApplyConfiguration> NodeAffinity; /*`json:"nodeAffinity,omitempty"`*/
    public ж<@string> VolumeAttributesClassName; /*`json:"volumeAttributesClassName,omitempty"`*/
}

public static ж<PersistentVolumeSpecApplyConfiguration> PersistentVolumeSpec() {
    return Ꮡ(new PersistentVolumeSpecApplyConfiguration());
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithCapacity⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Capacity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithGCEPersistentDisk⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<GCEPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.GCEPersistentDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithAWSElasticBlockStore⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AWSElasticBlockStoreVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.AWSElasticBlockStore = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithHostPath⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<HostPathVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.HostPath = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithGlusterfs⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<GlusterfsPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.Glusterfs = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithNFS⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<NFSVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.NFS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithRBD⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<RBDPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.RBD = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithISCSI⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ISCSIPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.ISCSI = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithCinder⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CinderPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.Cinder = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithCephFS⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CephFSPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.CephFS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithFC⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FCVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.FC = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithFlocker⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FlockerVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.Flocker = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithFlexVolume⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<FlexPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.FlexVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithAzureFile⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AzureFilePersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.AzureFile = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithVsphereVolume⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<VsphereVirtualDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.VsphereVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithQuobyte⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<QuobyteVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.Quobyte = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithAzureDisk⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<AzureDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.AzureDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithPhotonPersistentDisk⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<PhotonPersistentDiskVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.PhotonPersistentDisk = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithPortworxVolume⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<PortworxVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.PortworxVolume = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithScaleIO⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ScaleIOPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.ScaleIO = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithLocal⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<LocalVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.Local = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithStorageOS⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<StorageOSPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.StorageOS = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithCSI⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<CSIPersistentVolumeSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PersistentVolumeSourceApplyConfiguration.CSI = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithAccessModes⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.AccessModes = append(b.AccessModes, values[i]);
    }
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithClaimRef⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<ObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ClaimRef = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithPersistentVolumeReclaimPolicy⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeReclaimPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PersistentVolumeReclaimPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithStorageClassName⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StorageClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithMountOptions⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.MountOptions = append(b.MountOptions, values[i]);
    }
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithVolumeMode⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, corev1.PersistentVolumeMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithNodeAffinity⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, ж<VolumeNodeAffinityApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.NodeAffinity = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeSpecApplyConfiguration> WithVolumeAttributesClassName⁔(/*this*/ ж<PersistentVolumeSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeAttributesClassName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
