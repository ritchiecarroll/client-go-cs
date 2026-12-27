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

namespace go.k8s.io.api.core;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ref AWSElasticBlockStoreVolumeSource @in, ж<AWSElasticBlockStoreVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AWSElasticBlockStoreVolumeSource> DeepCopy⁔(/*this*/ ж<AWSElasticBlockStoreVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AWSElasticBlockStoreVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Affinity> Ꮡin, ж<Affinity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NodeAffinity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeAffinity, Ꮡout.ᏑNodeAffinity);
        outΔ1.ValueSlot = @new<NodeAffinity>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.PodAffinity != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPodAffinity, Ꮡout.ᏑPodAffinity);
        outΔ2.ValueSlot = @new<PodAffinity>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.PodAntiAffinity != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPodAntiAffinity, Ꮡout.ᏑPodAntiAffinity);
        outΔ3.ValueSlot = @new<PodAntiAffinity>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<Affinity> DeepCopy⁔(/*this*/ ж<Affinity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Affinity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AppArmorProfile> Ꮡin, ж<AppArmorProfile> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.LocalhostProfile != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLocalhostProfile, Ꮡout.ᏑLocalhostProfile);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<AppArmorProfile> DeepCopy⁔(/*this*/ ж<AppArmorProfile> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AppArmorProfile>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref AttachedVolume @in, ж<AttachedVolume> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AttachedVolume> DeepCopy⁔(/*this*/ ж<AttachedVolume> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AttachedVolume>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AvoidPods> Ꮡin, ж<AvoidPods> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PreferAvoidPods != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPreferAvoidPods, Ꮡout.ᏑPreferAvoidPods);
        outΔ1.ValueSlot = new slice<PreferAvoidPodsEntry>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<AvoidPods> DeepCopy⁔(/*this*/ ж<AvoidPods> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AvoidPods>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AzureDiskVolumeSource> Ꮡin, ж<AzureDiskVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CachingMode != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCachingMode, Ꮡout.ᏑCachingMode);
        outΔ1.ValueSlot = @new<AzureDataDiskCachingMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.FSType != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFSType, Ꮡout.ᏑFSType);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.ReadOnly != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑReadOnly, Ꮡout.ᏑReadOnly);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.Kind != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑKind, Ꮡout.ᏑKind);
        outΔ4.ValueSlot = @new<AzureDataDiskKind>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<AzureDiskVolumeSource> DeepCopy⁔(/*this*/ ж<AzureDiskVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AzureDiskVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<AzureFilePersistentVolumeSource> Ꮡin, ж<AzureFilePersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretNamespace != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretNamespace, Ꮡout.ᏑSecretNamespace);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<AzureFilePersistentVolumeSource> DeepCopy⁔(/*this*/ ж<AzureFilePersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AzureFilePersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref AzureFileVolumeSource @in, ж<AzureFileVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AzureFileVolumeSource> DeepCopy⁔(/*this*/ ж<AzureFileVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AzureFileVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Binding> Ꮡin, ж<Binding> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Target = @in.Target;
    return;
}

internal static ж<Binding> DeepCopy⁔(/*this*/ ж<Binding> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Binding>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Binding> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new BindingжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIPersistentVolumeSource> Ꮡin, ж<CSIPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.VolumeAttributes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVolumeAttributes, Ꮡout.ᏑVolumeAttributes);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.ControllerPublishSecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑControllerPublishSecretRef, Ꮡout.ᏑControllerPublishSecretRef);
        outΔ2.ValueSlot = @new<SecretReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.NodeStageSecretRef != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNodeStageSecretRef, Ꮡout.ᏑNodeStageSecretRef);
        outΔ3.ValueSlot = @new<SecretReference>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.NodePublishSecretRef != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNodePublishSecretRef, Ꮡout.ᏑNodePublishSecretRef);
        outΔ4.ValueSlot = @new<SecretReference>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.ControllerExpandSecretRef != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑControllerExpandSecretRef, Ꮡout.ᏑControllerExpandSecretRef);
        outΔ5.ValueSlot = @new<SecretReference>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.NodeExpandSecretRef != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑNodeExpandSecretRef, Ꮡout.ᏑNodeExpandSecretRef);
        outΔ6.ValueSlot = @new<SecretReference>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    return;
}

internal static ж<CSIPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<CSIPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIVolumeSource> Ꮡin, ж<CSIVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ReadOnly != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReadOnly, Ꮡout.ᏑReadOnly);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.FSType != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFSType, Ꮡout.ᏑFSType);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.VolumeAttributes != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑVolumeAttributes, Ꮡout.ᏑVolumeAttributes);
        outΔ3.ValueSlot = new map<@string, @string>(len(inΔ3.ValueSlot));
        foreach (var (key, val) in inΔ3.ValueSlot) {
            (outΔ3.ValueSlot)[key] = val;
        }
    }
    if (@in.NodePublishSecretRef != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNodePublishSecretRef, Ꮡout.ᏑNodePublishSecretRef);
        outΔ4.ValueSlot = @new<LocalObjectReference>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<CSIVolumeSource> DeepCopy⁔(/*this*/ ж<CSIVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Capabilities> Ꮡin, ж<Capabilities> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Add != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAdd, Ꮡout.ᏑAdd);
        outΔ1.ValueSlot = new slice<Capability>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Drop != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDrop, Ꮡout.ᏑDrop);
        outΔ2.ValueSlot = new slice<Capability>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<Capabilities> DeepCopy⁔(/*this*/ ж<Capabilities> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Capabilities>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CephFSPersistentVolumeSource> Ꮡin, ж<CephFSPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Monitors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMonitors, Ꮡout.ᏑMonitors);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<SecretReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<CephFSPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<CephFSPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CephFSPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CephFSVolumeSource> Ꮡin, ж<CephFSVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Monitors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMonitors, Ꮡout.ᏑMonitors);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<LocalObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<CephFSVolumeSource> DeepCopy⁔(/*this*/ ж<CephFSVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CephFSVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CinderPersistentVolumeSource> Ꮡin, ж<CinderPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<SecretReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<CinderPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<CinderPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CinderPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CinderVolumeSource> Ꮡin, ж<CinderVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<LocalObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<CinderVolumeSource> DeepCopy⁔(/*this*/ ж<CinderVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CinderVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClientIPConfig> Ꮡin, ж<ClientIPConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TimeoutSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeoutSeconds, Ꮡout.ᏑTimeoutSeconds);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ClientIPConfig> DeepCopy⁔(/*this*/ ж<ClientIPConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClientIPConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterTrustBundleProjection> Ꮡin, ж<ClusterTrustBundleProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Name != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑName, Ꮡout.ᏑName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SignerName != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSignerName, Ꮡout.ᏑSignerName);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.LabelSelector != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector);
        outΔ3.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.Optional != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ4.ValueSlot = @new<bool>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.User != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ5.ValueSlot = @new<int64>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<ClusterTrustBundleProjection> DeepCopy⁔(/*this*/ ж<ClusterTrustBundleProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundleProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ComponentCondition @in, ж<ComponentCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ComponentCondition> DeepCopy⁔(/*this*/ ж<ComponentCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ComponentCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ComponentStatus> Ꮡin, ж<ComponentStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<ComponentCondition>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ComponentStatus> DeepCopy⁔(/*this*/ ж<ComponentStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ComponentStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ComponentStatus> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ComponentStatusжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ComponentStatusList> Ꮡin, ж<ComponentStatusList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ComponentStatus>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ComponentStatusList> DeepCopy⁔(/*this*/ ж<ComponentStatusList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ComponentStatusList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ComponentStatusList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ComponentStatusListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMap> Ꮡin, ж<ConfigMap> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Immutable != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑImmutable, Ꮡout.ᏑImmutable);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Data != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑData, Ꮡout.ᏑData);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.BinaryData != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBinaryData, Ꮡout.ᏑBinaryData);
        outΔ3.ValueSlot = new map<@string, slice<byte>>(len(inΔ3.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ3.ValueSlot) {
            ref var val = ref heap<slice<byte>>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<byte>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ3.ValueSlot)[key] = default;
            } else {
                var (inΔ4, outΔ4) = (Ꮡval, ᏑoutVal);
                outΔ4.ValueSlot = new slice<byte>(len(inΔ4.ValueSlot));
                copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
            }
            (outΔ3.ValueSlot)[key] = outVal;
        }
    }
    return;
}

internal static ж<ConfigMap> DeepCopy⁔(/*this*/ ж<ConfigMap> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMap>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ConfigMap> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ConfigMapжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMapEnvSource> Ꮡin, ж<ConfigMapEnvSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Optional != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ConfigMapEnvSource> DeepCopy⁔(/*this*/ ж<ConfigMapEnvSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapEnvSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMapKeySelector> Ꮡin, ж<ConfigMapKeySelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Optional != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ConfigMapKeySelector> DeepCopy⁔(/*this*/ ж<ConfigMapKeySelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapKeySelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMapList> Ꮡin, ж<ConfigMapList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ConfigMap>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ConfigMapList> DeepCopy⁔(/*this*/ ж<ConfigMapList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ConfigMapList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ConfigMapListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ConfigMapNodeConfigSource @in, ж<ConfigMapNodeConfigSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ConfigMapNodeConfigSource> DeepCopy⁔(/*this*/ ж<ConfigMapNodeConfigSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapNodeConfigSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMapProjection> Ꮡin, ж<ConfigMapProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<KeyToPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Optional != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ConfigMapProjection> DeepCopy⁔(/*this*/ ж<ConfigMapProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ConfigMapVolumeSource> Ꮡin, ж<ConfigMapVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<KeyToPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.DefaultMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDefaultMode, Ꮡout.ᏑDefaultMode);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Optional != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.DefaultUser != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDefaultUser, Ꮡout.ᏑDefaultUser);
        outΔ4.ValueSlot = @new<int64>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<ConfigMapVolumeSource> DeepCopy⁔(/*this*/ ж<ConfigMapVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ConfigMapVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Container> Ꮡin, ж<Container> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Command != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCommand, Ꮡout.ᏑCommand);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Args != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑArgs, Ꮡout.ᏑArgs);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Ports != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ3.ValueSlot = new slice<ContainerPort>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.EnvFrom != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑEnvFrom, Ꮡout.ᏑEnvFrom);
        outΔ4.ValueSlot = new slice<EnvFromSource>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.Env != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑEnv, Ꮡout.ᏑEnv);
        outΔ5.ValueSlot = new slice<EnvVar>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    Ꮡin.ᏑResources.DeepCopyInto(Ꮡout.ᏑResources);
    if (@in.ResizePolicy != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑResizePolicy, Ꮡout.ᏑResizePolicy);
        outΔ6.ValueSlot = new slice<ContainerResizePolicy>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.RestartPolicy != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑRestartPolicy, Ꮡout.ᏑRestartPolicy);
        outΔ7.ValueSlot = @new<ContainerRestartPolicy>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.RestartPolicyRules != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑRestartPolicyRules, Ꮡout.ᏑRestartPolicyRules);
        outΔ8.ValueSlot = new slice<ContainerRestartRule>(len(inΔ8.ValueSlot));
        foreach (var i in range(len(inΔ8.ValueSlot))) {
            Ꮡ((inΔ8.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ8.ValueSlot), i));
        }
    }
    if (@in.VolumeMounts != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑVolumeMounts, Ꮡout.ᏑVolumeMounts);
        outΔ9.ValueSlot = new slice<VolumeMount>(len(inΔ9.ValueSlot));
        foreach (var i in range(len(inΔ9.ValueSlot))) {
            Ꮡ((inΔ9.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ9.ValueSlot), i));
        }
    }
    if (@in.VolumeDevices != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑVolumeDevices, Ꮡout.ᏑVolumeDevices);
        outΔ10.ValueSlot = new slice<VolumeDevice>(len(inΔ10.ValueSlot));
        copy(outΔ10.ValueSlot, inΔ10.ValueSlot);
    }
    if (@in.LivenessProbe != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑLivenessProbe, Ꮡout.ᏑLivenessProbe);
        outΔ11.ValueSlot = @new<Probe>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.ReadinessProbe != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑReadinessProbe, Ꮡout.ᏑReadinessProbe);
        outΔ12.ValueSlot = @new<Probe>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.StartupProbe != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑStartupProbe, Ꮡout.ᏑStartupProbe);
        outΔ13.ValueSlot = @new<Probe>();
        (inΔ13.ValueSlot).DeepCopyInto(outΔ13.ValueSlot);
    }
    if (@in.Lifecycle != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑLifecycle, Ꮡout.ᏑLifecycle);
        outΔ14.ValueSlot = @new<Lifecycle>();
        (inΔ14.ValueSlot).DeepCopyInto(outΔ14.ValueSlot);
    }
    if (@in.SecurityContext != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑSecurityContext, Ꮡout.ᏑSecurityContext);
        outΔ15.ValueSlot = @new<SecurityContext>();
        (inΔ15.ValueSlot).DeepCopyInto(outΔ15.ValueSlot);
    }
    return;
}

internal static ж<Container> DeepCopy⁔(/*this*/ ж<Container> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Container>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerExtendedResourceRequest @in, ж<ContainerExtendedResourceRequest> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ContainerExtendedResourceRequest> DeepCopy⁔(/*this*/ ж<ContainerExtendedResourceRequest> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerExtendedResourceRequest>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerImage> Ꮡin, ж<ContainerImage> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Names != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNames, Ꮡout.ᏑNames);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ContainerImage> DeepCopy⁔(/*this*/ ж<ContainerImage> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerImage>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerPort @in, ж<ContainerPort> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ContainerPort> DeepCopy⁔(/*this*/ ж<ContainerPort> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerPort>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerResizePolicy @in, ж<ContainerResizePolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ContainerResizePolicy> DeepCopy⁔(/*this*/ ж<ContainerResizePolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerResizePolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerRestartRule> Ꮡin, ж<ContainerRestartRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ExitCodes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExitCodes, Ꮡout.ᏑExitCodes);
        outΔ1.ValueSlot = @new<ContainerRestartRuleOnExitCodes>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ContainerRestartRule> DeepCopy⁔(/*this*/ ж<ContainerRestartRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerRestartRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerRestartRuleOnExitCodes> Ꮡin, ж<ContainerRestartRuleOnExitCodes> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<int32>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ContainerRestartRuleOnExitCodes> DeepCopy⁔(/*this*/ ж<ContainerRestartRuleOnExitCodes> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerRestartRuleOnExitCodes>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerState> Ꮡin, ж<ContainerState> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Waiting != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑWaiting, Ꮡout.ᏑWaiting);
        outΔ1.ValueSlot = @new<ContainerStateWaiting>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Running != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRunning, Ꮡout.ᏑRunning);
        outΔ2.ValueSlot = @new<ContainerStateRunning>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Terminated != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTerminated, Ꮡout.ᏑTerminated);
        outΔ3.ValueSlot = @new<ContainerStateTerminated>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<ContainerState> DeepCopy⁔(/*this*/ ж<ContainerState> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerState>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerStateRunning @in, ж<ContainerStateRunning> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.StartedAt.DeepCopyInto(Ꮡout.ᏑStartedAt);
    return;
}

internal static ж<ContainerStateRunning> DeepCopy⁔(/*this*/ ж<ContainerStateRunning> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerStateRunning>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerStateTerminated @in, ж<ContainerStateTerminated> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.StartedAt.DeepCopyInto(Ꮡout.ᏑStartedAt);
    @in.FinishedAt.DeepCopyInto(Ꮡout.ᏑFinishedAt);
    return;
}

internal static ж<ContainerStateTerminated> DeepCopy⁔(/*this*/ ж<ContainerStateTerminated> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerStateTerminated>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ContainerStateWaiting @in, ж<ContainerStateWaiting> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ContainerStateWaiting> DeepCopy⁔(/*this*/ ж<ContainerStateWaiting> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerStateWaiting>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerStatus> Ꮡin, ж<ContainerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑState.DeepCopyInto(Ꮡout.ᏑState);
    Ꮡin.ᏑLastTerminationState.DeepCopyInto(Ꮡout.ᏑLastTerminationState);
    if (@in.Started != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStarted, Ꮡout.ᏑStarted);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.AllocatedResources != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAllocatedResources, Ꮡout.ᏑAllocatedResources);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Resources != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ3.ValueSlot = @new<ResourceRequirements>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.VolumeMounts != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑVolumeMounts, Ꮡout.ᏑVolumeMounts);
        outΔ4.ValueSlot = new slice<VolumeMountStatus>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.User != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ5.ValueSlot = @new<ContainerUser>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.AllocatedResourcesStatus != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑAllocatedResourcesStatus, Ꮡout.ᏑAllocatedResourcesStatus);
        outΔ6.ValueSlot = new slice<ResourceStatus>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    if (@in.StopSignal != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑStopSignal, Ꮡout.ᏑStopSignal);
        outΔ7.ValueSlot = @new<Signal>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<ContainerStatus> DeepCopy⁔(/*this*/ ж<ContainerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerUser> Ꮡin, ж<ContainerUser> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Linux != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLinux, Ꮡout.ᏑLinux);
        outΔ1.ValueSlot = @new<LinuxContainerUser>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ContainerUser> DeepCopy⁔(/*this*/ ж<ContainerUser> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerUser>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref DaemonEndpoint @in, ж<DaemonEndpoint> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<DaemonEndpoint> DeepCopy⁔(/*this*/ ж<DaemonEndpoint> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonEndpoint>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DownwardAPIProjection> Ꮡin, ж<DownwardAPIProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<DownwardAPIVolumeFile>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DownwardAPIProjection> DeepCopy⁔(/*this*/ ж<DownwardAPIProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DownwardAPIProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DownwardAPIVolumeFile> Ꮡin, ж<DownwardAPIVolumeFile> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.FieldRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFieldRef, Ꮡout.ᏑFieldRef);
        outΔ1.ValueSlot = @new<ObjectFieldSelector>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceFieldRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceFieldRef, Ꮡout.ᏑResourceFieldRef);
        outΔ2.ValueSlot = @new<ResourceFieldSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Mode != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMode, Ꮡout.ᏑMode);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.User != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ4.ValueSlot = @new<int64>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<DownwardAPIVolumeFile> DeepCopy⁔(/*this*/ ж<DownwardAPIVolumeFile> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DownwardAPIVolumeFile>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DownwardAPIVolumeSource> Ꮡin, ж<DownwardAPIVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<DownwardAPIVolumeFile>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.DefaultMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDefaultMode, Ꮡout.ᏑDefaultMode);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.DefaultUser != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDefaultUser, Ꮡout.ᏑDefaultUser);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<DownwardAPIVolumeSource> DeepCopy⁔(/*this*/ ж<DownwardAPIVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DownwardAPIVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EmptyDirVolumeSource> Ꮡin, ж<EmptyDirVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SizeLimit != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSizeLimit, Ꮡout.ᏑSizeLimit);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.Mode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMode, Ꮡout.ᏑMode);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<EmptyDirVolumeSource> DeepCopy⁔(/*this*/ ж<EmptyDirVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EmptyDirVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointAddress> Ꮡin, ж<EndpointAddress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NodeName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeName, Ꮡout.ᏑNodeName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.TargetRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTargetRef, Ꮡout.ᏑTargetRef);
        outΔ2.ValueSlot = @new<ObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<EndpointAddress> DeepCopy⁔(/*this*/ ж<EndpointAddress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointAddress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointPort> Ꮡin, ж<EndpointPort> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AppProtocol != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAppProtocol, Ꮡout.ᏑAppProtocol);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<EndpointPort> DeepCopy⁔(/*this*/ ж<EndpointPort> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointPort>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointSubset> Ꮡin, ж<EndpointSubset> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Addresses != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAddresses, Ꮡout.ᏑAddresses);
        outΔ1.ValueSlot = new slice<EndpointAddress>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.NotReadyAddresses != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNotReadyAddresses, Ꮡout.ᏑNotReadyAddresses);
        outΔ2.ValueSlot = new slice<EndpointAddress>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Ports != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ3.ValueSlot = new slice<EndpointPort>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EndpointSubset> DeepCopy⁔(/*this*/ ж<EndpointSubset> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointSubset>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Endpoints> Ꮡin, ж<Endpoints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Subsets != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSubsets, Ꮡout.ᏑSubsets);
        outΔ1.ValueSlot = new slice<EndpointSubset>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Endpoints> DeepCopy⁔(/*this*/ ж<Endpoints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Endpoints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Endpoints> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EndpointsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EndpointsList> Ꮡin, ж<EndpointsList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Endpoints>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EndpointsList> DeepCopy⁔(/*this*/ ж<EndpointsList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EndpointsList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EndpointsList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EndpointsListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EnvFromSource> Ꮡin, ж<EnvFromSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ConfigMapRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConfigMapRef, Ꮡout.ᏑConfigMapRef);
        outΔ1.ValueSlot = @new<ConfigMapEnvSource>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<SecretEnvSource>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<EnvFromSource> DeepCopy⁔(/*this*/ ж<EnvFromSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EnvFromSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EnvVar> Ꮡin, ж<EnvVar> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ValueFrom != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValueFrom, Ꮡout.ᏑValueFrom);
        outΔ1.ValueSlot = @new<EnvVarSource>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<EnvVar> DeepCopy⁔(/*this*/ ж<EnvVar> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EnvVar>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EnvVarSource> Ꮡin, ж<EnvVarSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.FieldRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFieldRef, Ꮡout.ᏑFieldRef);
        outΔ1.ValueSlot = @new<ObjectFieldSelector>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceFieldRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceFieldRef, Ꮡout.ᏑResourceFieldRef);
        outΔ2.ValueSlot = @new<ResourceFieldSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.ConfigMapKeyRef != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConfigMapKeyRef, Ꮡout.ᏑConfigMapKeyRef);
        outΔ3.ValueSlot = @new<ConfigMapKeySelector>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.SecretKeyRef != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑSecretKeyRef, Ꮡout.ᏑSecretKeyRef);
        outΔ4.ValueSlot = @new<SecretKeySelector>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.FileKeyRef != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑFileKeyRef, Ꮡout.ᏑFileKeyRef);
        outΔ5.ValueSlot = @new<FileKeySelector>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    return;
}

internal static ж<EnvVarSource> DeepCopy⁔(/*this*/ ж<EnvVarSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EnvVarSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EphemeralContainer> Ꮡin, ж<EphemeralContainer> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑEphemeralContainerCommon.DeepCopyInto(Ꮡout.ᏑEphemeralContainerCommon);
    return;
}

internal static ж<EphemeralContainer> DeepCopy⁔(/*this*/ ж<EphemeralContainer> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EphemeralContainer>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EphemeralContainerCommon> Ꮡin, ж<EphemeralContainerCommon> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Command != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCommand, Ꮡout.ᏑCommand);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Args != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑArgs, Ꮡout.ᏑArgs);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Ports != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ3.ValueSlot = new slice<ContainerPort>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.EnvFrom != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑEnvFrom, Ꮡout.ᏑEnvFrom);
        outΔ4.ValueSlot = new slice<EnvFromSource>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.Env != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑEnv, Ꮡout.ᏑEnv);
        outΔ5.ValueSlot = new slice<EnvVar>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    Ꮡin.ᏑResources.DeepCopyInto(Ꮡout.ᏑResources);
    if (@in.ResizePolicy != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑResizePolicy, Ꮡout.ᏑResizePolicy);
        outΔ6.ValueSlot = new slice<ContainerResizePolicy>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.RestartPolicy != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑRestartPolicy, Ꮡout.ᏑRestartPolicy);
        outΔ7.ValueSlot = @new<ContainerRestartPolicy>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.RestartPolicyRules != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑRestartPolicyRules, Ꮡout.ᏑRestartPolicyRules);
        outΔ8.ValueSlot = new slice<ContainerRestartRule>(len(inΔ8.ValueSlot));
        foreach (var i in range(len(inΔ8.ValueSlot))) {
            Ꮡ((inΔ8.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ8.ValueSlot), i));
        }
    }
    if (@in.VolumeMounts != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑVolumeMounts, Ꮡout.ᏑVolumeMounts);
        outΔ9.ValueSlot = new slice<VolumeMount>(len(inΔ9.ValueSlot));
        foreach (var i in range(len(inΔ9.ValueSlot))) {
            Ꮡ((inΔ9.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ9.ValueSlot), i));
        }
    }
    if (@in.VolumeDevices != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑVolumeDevices, Ꮡout.ᏑVolumeDevices);
        outΔ10.ValueSlot = new slice<VolumeDevice>(len(inΔ10.ValueSlot));
        copy(outΔ10.ValueSlot, inΔ10.ValueSlot);
    }
    if (@in.LivenessProbe != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑLivenessProbe, Ꮡout.ᏑLivenessProbe);
        outΔ11.ValueSlot = @new<Probe>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.ReadinessProbe != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑReadinessProbe, Ꮡout.ᏑReadinessProbe);
        outΔ12.ValueSlot = @new<Probe>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.StartupProbe != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑStartupProbe, Ꮡout.ᏑStartupProbe);
        outΔ13.ValueSlot = @new<Probe>();
        (inΔ13.ValueSlot).DeepCopyInto(outΔ13.ValueSlot);
    }
    if (@in.Lifecycle != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑLifecycle, Ꮡout.ᏑLifecycle);
        outΔ14.ValueSlot = @new<Lifecycle>();
        (inΔ14.ValueSlot).DeepCopyInto(outΔ14.ValueSlot);
    }
    if (@in.SecurityContext != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑSecurityContext, Ꮡout.ᏑSecurityContext);
        outΔ15.ValueSlot = @new<SecurityContext>();
        (inΔ15.ValueSlot).DeepCopyInto(outΔ15.ValueSlot);
    }
    return;
}

internal static ж<EphemeralContainerCommon> DeepCopy⁔(/*this*/ ж<EphemeralContainerCommon> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EphemeralContainerCommon>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EphemeralVolumeSource> Ꮡin, ж<EphemeralVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.VolumeClaimTemplate != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVolumeClaimTemplate, Ꮡout.ᏑVolumeClaimTemplate);
        outΔ1.ValueSlot = @new<PersistentVolumeClaimTemplate>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<EphemeralVolumeSource> DeepCopy⁔(/*this*/ ж<EphemeralVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EphemeralVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Event> Ꮡin, ж<Event> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.InvolvedObject = @in.InvolvedObject;
    @out.Source = @in.Source;
    @in.FirstTimestamp.DeepCopyInto(Ꮡout.ᏑFirstTimestamp);
    @in.LastTimestamp.DeepCopyInto(Ꮡout.ᏑLastTimestamp);
    @in.EventTime.DeepCopyInto(Ꮡout.ᏑEventTime);
    if (@in.Series != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSeries, Ꮡout.ᏑSeries);
        outΔ1.ValueSlot = @new<EventSeries>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Related != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRelated, Ꮡout.ᏑRelated);
        outΔ2.ValueSlot = @new<ObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<Event> DeepCopy⁔(/*this*/ ж<Event> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Event>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Event> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EventжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EventList> Ꮡin, ж<EventList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Event>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EventList> DeepCopy⁔(/*this*/ ж<EventList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EventList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EventList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EventListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref EventSeries @in, ж<EventSeries> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastObservedTime.DeepCopyInto(Ꮡout.ᏑLastObservedTime);
    return;
}

internal static ж<EventSeries> DeepCopy⁔(/*this*/ ж<EventSeries> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EventSeries>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref EventSource @in, ж<EventSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<EventSource> DeepCopy⁔(/*this*/ ж<EventSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EventSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionResponder> Ꮡin, ж<EvictionResponder> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Priority != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<EvictionResponder> DeepCopy⁔(/*this*/ ж<EvictionResponder> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionResponder>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExecAction> Ꮡin, ж<ExecAction> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Command != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCommand, Ꮡout.ᏑCommand);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ExecAction> DeepCopy⁔(/*this*/ ж<ExecAction> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExecAction>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FCVolumeSource> Ꮡin, ж<FCVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TargetWWNs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTargetWWNs, Ꮡout.ᏑTargetWWNs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Lun != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLun, Ꮡout.ᏑLun);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.WWIDs != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑWWIDs, Ꮡout.ᏑWWIDs);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<FCVolumeSource> DeepCopy⁔(/*this*/ ж<FCVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FCVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FileKeySelector> Ꮡin, ж<FileKeySelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Optional != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<FileKeySelector> DeepCopy⁔(/*this*/ ж<FileKeySelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FileKeySelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlexPersistentVolumeSource> Ꮡin, ж<FlexPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<SecretReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Options != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOptions, Ꮡout.ᏑOptions);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<FlexPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<FlexPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlexPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FlexVolumeSource> Ꮡin, ж<FlexVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<LocalObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Options != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOptions, Ꮡout.ᏑOptions);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<FlexVolumeSource> DeepCopy⁔(/*this*/ ж<FlexVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlexVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref FlockerVolumeSource @in, ж<FlockerVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<FlockerVolumeSource> DeepCopy⁔(/*this*/ ж<FlockerVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FlockerVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GCEPersistentDiskVolumeSource @in, ж<GCEPersistentDiskVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GCEPersistentDiskVolumeSource> DeepCopy⁔(/*this*/ ж<GCEPersistentDiskVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GCEPersistentDiskVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<GRPCAction> Ꮡin, ж<GRPCAction> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Service != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑService, Ꮡout.ᏑService);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Mode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMode, Ꮡout.ᏑMode);
        outΔ2.ValueSlot = @new<GRPCProbeMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<GRPCAction> DeepCopy⁔(/*this*/ ж<GRPCAction> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GRPCAction>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GitRepoVolumeSource @in, ж<GitRepoVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GitRepoVolumeSource> DeepCopy⁔(/*this*/ ж<GitRepoVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GitRepoVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<GlusterfsPersistentVolumeSource> Ꮡin, ж<GlusterfsPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.EndpointsNamespace != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑEndpointsNamespace, Ꮡout.ᏑEndpointsNamespace);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<GlusterfsPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<GlusterfsPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GlusterfsPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GlusterfsVolumeSource @in, ж<GlusterfsVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GlusterfsVolumeSource> DeepCopy⁔(/*this*/ ж<GlusterfsVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GlusterfsVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HTTPGetAction> Ꮡin, ж<HTTPGetAction> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Port = @in.Port;
    if (@in.HTTPHeaders != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHTTPHeaders, Ꮡout.ᏑHTTPHeaders);
        outΔ1.ValueSlot = new slice<HTTPHeader>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Protocol != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑProtocol, Ꮡout.ᏑProtocol);
        outΔ2.ValueSlot = @new<HTTPProtocol>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<HTTPGetAction> DeepCopy⁔(/*this*/ ж<HTTPGetAction> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPGetAction>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref HTTPHeader @in, ж<HTTPHeader> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<HTTPHeader> DeepCopy⁔(/*this*/ ж<HTTPHeader> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPHeader>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HostAlias> Ꮡin, ж<HostAlias> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Hostnames != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHostnames, Ꮡout.ᏑHostnames);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<HostAlias> DeepCopy⁔(/*this*/ ж<HostAlias> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HostAlias>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref HostIP @in, ж<HostIP> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<HostIP> DeepCopy⁔(/*this*/ ж<HostIP> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HostIP>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HostPathVolumeSource> Ꮡin, ж<HostPathVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Type != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑType, Ꮡout.ᏑType);
        outΔ1.ValueSlot = @new<HostPathType>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<HostPathVolumeSource> DeepCopy⁔(/*this*/ ж<HostPathVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HostPathVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ISCSIPersistentVolumeSource> Ꮡin, ж<ISCSIPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Portals != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPortals, Ꮡout.ᏑPortals);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<SecretReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.InitiatorName != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑInitiatorName, Ꮡout.ᏑInitiatorName);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<ISCSIPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<ISCSIPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ISCSIPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ISCSIVolumeSource> Ꮡin, ж<ISCSIVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Portals != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPortals, Ꮡout.ᏑPortals);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<LocalObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.InitiatorName != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑInitiatorName, Ꮡout.ᏑInitiatorName);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<ISCSIVolumeSource> DeepCopy⁔(/*this*/ ж<ISCSIVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ISCSIVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ImageVolumeSource @in, ж<ImageVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ImageVolumeSource> DeepCopy⁔(/*this*/ ж<ImageVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ImageVolumeStatus @in, ж<ImageVolumeStatus> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ImageVolumeStatus> DeepCopy⁔(/*this*/ ж<ImageVolumeStatus> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ImageVolumeStatus>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<KeyToPath> Ꮡin, ж<KeyToPath> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Mode != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMode, Ꮡout.ᏑMode);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.User != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<KeyToPath> DeepCopy⁔(/*this*/ ж<KeyToPath> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<KeyToPath>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Lifecycle> Ꮡin, ж<Lifecycle> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PostStart != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPostStart, Ꮡout.ᏑPostStart);
        outΔ1.ValueSlot = @new<LifecycleHandler>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.PreStop != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPreStop, Ꮡout.ᏑPreStop);
        outΔ2.ValueSlot = @new<LifecycleHandler>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.StopSignal != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑStopSignal, Ꮡout.ᏑStopSignal);
        outΔ3.ValueSlot = @new<Signal>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<Lifecycle> DeepCopy⁔(/*this*/ ж<Lifecycle> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Lifecycle>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LifecycleHandler> Ꮡin, ж<LifecycleHandler> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Exec != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExec, Ꮡout.ᏑExec);
        outΔ1.ValueSlot = @new<ExecAction>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.HTTPGet != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑHTTPGet, Ꮡout.ᏑHTTPGet);
        outΔ2.ValueSlot = @new<HTTPGetAction>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.TCPSocket != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTCPSocket, Ꮡout.ᏑTCPSocket);
        outΔ3.ValueSlot = @new<TCPSocketAction>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.Sleep != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑSleep, Ꮡout.ᏑSleep);
        outΔ4.ValueSlot = @new<SleepAction>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<LifecycleHandler> DeepCopy⁔(/*this*/ ж<LifecycleHandler> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LifecycleHandler>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitRange> Ꮡin, ж<LimitRange> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<LimitRange> DeepCopy⁔(/*this*/ ж<LimitRange> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitRange>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LimitRange> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LimitRangeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitRangeItem> Ꮡin, ж<LimitRangeItem> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Max != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMax, Ꮡout.ᏑMax);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Min != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMin, Ꮡout.ᏑMin);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2;
        }
    }
    if (@in.Default != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDefault, Ꮡout.ᏑDefault);
        outΔ3.ValueSlot = new ResourceList(len(inΔ3.ValueSlot));
        foreach (var (key, val) in inΔ3.ValueSlot) {
            var evalᴛ3 = val.DeepCopy();
            (outΔ3.ValueSlot)[key] = evalᴛ3;
        }
    }
    if (@in.DefaultRequest != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDefaultRequest, Ꮡout.ᏑDefaultRequest);
        outΔ4.ValueSlot = new ResourceList(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            var evalᴛ4 = val.DeepCopy();
            (outΔ4.ValueSlot)[key] = evalᴛ4;
        }
    }
    if (@in.MaxLimitRequestRatio != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑMaxLimitRequestRatio, Ꮡout.ᏑMaxLimitRequestRatio);
        outΔ5.ValueSlot = new ResourceList(len(inΔ5.ValueSlot));
        foreach (var (key, val) in inΔ5.ValueSlot) {
            var evalᴛ5 = val.DeepCopy();
            (outΔ5.ValueSlot)[key] = evalᴛ5;
        }
    }
    return;
}

internal static ж<LimitRangeItem> DeepCopy⁔(/*this*/ ж<LimitRangeItem> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitRangeItem>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitRangeList> Ꮡin, ж<LimitRangeList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<LimitRange>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LimitRangeList> DeepCopy⁔(/*this*/ ж<LimitRangeList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitRangeList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LimitRangeList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LimitRangeListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LimitRangeSpec> Ꮡin, ж<LimitRangeSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Limits != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLimits, Ꮡout.ᏑLimits);
        outΔ1.ValueSlot = new slice<LimitRangeItem>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LimitRangeSpec> DeepCopy⁔(/*this*/ ж<LimitRangeSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LimitRangeSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LinuxContainerUser> Ꮡin, ж<LinuxContainerUser> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SupplementalGroups != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSupplementalGroups, Ꮡout.ᏑSupplementalGroups);
        outΔ1.ValueSlot = new slice<int64>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<LinuxContainerUser> DeepCopy⁔(/*this*/ ж<LinuxContainerUser> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LinuxContainerUser>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<List> Ꮡin, ж<List> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.of(List.ᏑListMeta).DeepCopyInto(Ꮡout.of(List.ᏑListMeta));
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.of(List.ᏑItems), Ꮡout.of(List.ᏑItems));
        outΔ1.ValueSlot = new slice<runtime.RawExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<List> DeepCopy⁔(/*this*/ ж<List> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<List>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<List> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LoadBalancerIngress> Ꮡin, ж<LoadBalancerIngress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.IPMode != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIPMode, Ꮡout.ᏑIPMode);
        outΔ1.ValueSlot = @new<LoadBalancerIPMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Ports != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ2.ValueSlot = new slice<PortStatus>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LoadBalancerIngress> DeepCopy⁔(/*this*/ ж<LoadBalancerIngress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LoadBalancerIngress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LoadBalancerStatus> Ꮡin, ж<LoadBalancerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ingress != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngress, Ꮡout.ᏑIngress);
        outΔ1.ValueSlot = new slice<LoadBalancerIngress>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LoadBalancerStatus> DeepCopy⁔(/*this*/ ж<LoadBalancerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LoadBalancerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref LocalObjectReference @in, ж<LocalObjectReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<LocalObjectReference> DeepCopy⁔(/*this*/ ж<LocalObjectReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LocalObjectReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LocalVolumeSource> Ꮡin, ж<LocalVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.FSType != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFSType, Ꮡout.ᏑFSType);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<LocalVolumeSource> DeepCopy⁔(/*this*/ ж<LocalVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LocalVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ModifyVolumeStatus @in, ж<ModifyVolumeStatus> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ModifyVolumeStatus> DeepCopy⁔(/*this*/ ж<ModifyVolumeStatus> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ModifyVolumeStatus>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref NFSVolumeSource @in, ж<NFSVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<NFSVolumeSource> DeepCopy⁔(/*this*/ ж<NFSVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NFSVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Namespace> Ꮡin, ж<Namespace> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Namespace> DeepCopy⁔(/*this*/ ж<Namespace> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Namespace>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Namespace> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NamespaceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref NamespaceCondition @in, ж<NamespaceCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<NamespaceCondition> DeepCopy⁔(/*this*/ ж<NamespaceCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamespaceCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamespaceList> Ꮡin, ж<NamespaceList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Namespace>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NamespaceList> DeepCopy⁔(/*this*/ ж<NamespaceList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamespaceList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NamespaceList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NamespaceListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamespaceSpec> Ꮡin, ж<NamespaceSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Finalizers != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFinalizers, Ꮡout.ᏑFinalizers);
        outΔ1.ValueSlot = new slice<FinalizerName>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<NamespaceSpec> DeepCopy⁔(/*this*/ ж<NamespaceSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamespaceSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NamespaceStatus> Ꮡin, ж<NamespaceStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<NamespaceCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NamespaceStatus> DeepCopy⁔(/*this*/ ж<NamespaceStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NamespaceStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Node> Ꮡin, ж<Node> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Node> DeepCopy⁔(/*this*/ ж<Node> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Node>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Node> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NodeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref NodeAddress @in, ж<NodeAddress> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<NodeAddress> DeepCopy⁔(/*this*/ ж<NodeAddress> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAddress>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAffinity> Ꮡin, ж<NodeAffinity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RequiredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequiredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑRequiredDuringSchedulingIgnoredDuringExecution);
        outΔ1.ValueSlot = @new<NodeSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.PreferredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPreferredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑPreferredDuringSchedulingIgnoredDuringExecution);
        outΔ2.ValueSlot = new slice<PreferredSchedulingTerm>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NodeAffinity> DeepCopy⁔(/*this*/ ж<NodeAffinity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAffinity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableMappedResources> Ꮡin, ж<NodeAllocatableMappedResources> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Quantity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑQuantity, Ꮡout.ᏑQuantity);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<NodeAllocatableMappedResources> DeepCopy⁔(/*this*/ ж<NodeAllocatableMappedResources> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableMappedResources>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableOverheadResources> Ꮡin, ж<NodeAllocatableOverheadResources> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PerPod != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPerPod, Ꮡout.ᏑPerPod);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.PerContainer != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPerContainer, Ꮡout.ᏑPerContainer);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<NodeAllocatableOverheadResources> DeepCopy⁔(/*this*/ ж<NodeAllocatableOverheadResources> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableOverheadResources>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeAllocatableResourceClaimStatus> Ꮡin, ж<NodeAllocatableResourceClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Containers != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑContainers, Ꮡout.ᏑContainers);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Mapping != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMapping, Ꮡout.ᏑMapping);
        outΔ2.ValueSlot = new slice<NodeAllocatableMappedResources>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Overhead != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑOverhead, Ꮡout.ᏑOverhead);
        outΔ3.ValueSlot = new slice<NodeAllocatableOverheadResources>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NodeAllocatableResourceClaimStatus> DeepCopy⁔(/*this*/ ж<NodeAllocatableResourceClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeAllocatableResourceClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref NodeCondition @in, ж<NodeCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastHeartbeatTime.DeepCopyInto(Ꮡout.ᏑLastHeartbeatTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<NodeCondition> DeepCopy⁔(/*this*/ ж<NodeCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeConfigSource> Ꮡin, ж<NodeConfigSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ConfigMap != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConfigMap, Ꮡout.ᏑConfigMap);
        outΔ1.ValueSlot = @new<ConfigMapNodeConfigSource>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<NodeConfigSource> DeepCopy⁔(/*this*/ ж<NodeConfigSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeConfigSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeConfigStatus> Ꮡin, ж<NodeConfigStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Assigned != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAssigned, Ꮡout.ᏑAssigned);
        outΔ1.ValueSlot = @new<NodeConfigSource>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Active != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑActive, Ꮡout.ᏑActive);
        outΔ2.ValueSlot = @new<NodeConfigSource>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.LastKnownGood != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑLastKnownGood, Ꮡout.ᏑLastKnownGood);
        outΔ3.ValueSlot = @new<NodeConfigSource>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<NodeConfigStatus> DeepCopy⁔(/*this*/ ж<NodeConfigStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeConfigStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref NodeDaemonEndpoints @in, ж<NodeDaemonEndpoints> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.KubeletEndpoint = @in.KubeletEndpoint;
    return;
}

internal static ж<NodeDaemonEndpoints> DeepCopy⁔(/*this*/ ж<NodeDaemonEndpoints> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeDaemonEndpoints>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeFeatures> Ꮡin, ж<NodeFeatures> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SupplementalGroupsPolicy != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSupplementalGroupsPolicy, Ꮡout.ᏑSupplementalGroupsPolicy);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<NodeFeatures> DeepCopy⁔(/*this*/ ж<NodeFeatures> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeFeatures>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeList> Ꮡin, ж<NodeList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Node>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NodeList> DeepCopy⁔(/*this*/ ж<NodeList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NodeList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NodeListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodePodPreemptionPolicy> Ꮡin, ж<NodePodPreemptionPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.DisableResizePreemption != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDisableResizePreemption, Ꮡout.ᏑDisableResizePreemption);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<NodePodPreemptionPolicy> DeepCopy⁔(/*this*/ ж<NodePodPreemptionPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodePodPreemptionPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref NodeProxyOptions @in, ж<NodeProxyOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<NodeProxyOptions> DeepCopy⁔(/*this*/ ж<NodeProxyOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeProxyOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NodeProxyOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NodeProxyOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeRuntimeHandler> Ꮡin, ж<NodeRuntimeHandler> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Features != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑFeatures, Ꮡout.ᏑFeatures);
        outΔ1.ValueSlot = @new<NodeRuntimeHandlerFeatures>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<NodeRuntimeHandler> DeepCopy⁔(/*this*/ ж<NodeRuntimeHandler> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeRuntimeHandler>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeRuntimeHandlerFeatures> Ꮡin, ж<NodeRuntimeHandlerFeatures> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RecursiveReadOnlyMounts != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRecursiveReadOnlyMounts, Ꮡout.ᏑRecursiveReadOnlyMounts);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.UserNamespaces != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑUserNamespaces, Ꮡout.ᏑUserNamespaces);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<NodeRuntimeHandlerFeatures> DeepCopy⁔(/*this*/ ж<NodeRuntimeHandlerFeatures> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeRuntimeHandlerFeatures>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSelector> Ꮡin, ж<NodeSelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NodeSelectorTerms != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeSelectorTerms, Ꮡout.ᏑNodeSelectorTerms);
        outΔ1.ValueSlot = new slice<NodeSelectorTerm>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NodeSelector> DeepCopy⁔(/*this*/ ж<NodeSelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSelectorRequirement> Ꮡin, ж<NodeSelectorRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<NodeSelectorRequirement> DeepCopy⁔(/*this*/ ж<NodeSelectorRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSelectorRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSelectorTerm> Ꮡin, ж<NodeSelectorTerm> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MatchExpressions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMatchExpressions, Ꮡout.ᏑMatchExpressions);
        outΔ1.ValueSlot = new slice<NodeSelectorRequirement>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.MatchFields != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchFields, Ꮡout.ᏑMatchFields);
        outΔ2.ValueSlot = new slice<NodeSelectorRequirement>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NodeSelectorTerm> DeepCopy⁔(/*this*/ ж<NodeSelectorTerm> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSelectorTerm>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSpec> Ꮡin, ж<NodeSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodCIDRs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodCIDRs, Ꮡout.ᏑPodCIDRs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Taints != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTaints, Ꮡout.ᏑTaints);
        outΔ2.ValueSlot = new slice<Taint>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.ConfigSource != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConfigSource, Ꮡout.ᏑConfigSource);
        outΔ3.ValueSlot = @new<NodeConfigSource>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.PodPreemptionPolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑPodPreemptionPolicy, Ꮡout.ᏑPodPreemptionPolicy);
        outΔ4.ValueSlot = @new<NodePodPreemptionPolicy>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    return;
}

internal static ж<NodeSpec> DeepCopy⁔(/*this*/ ж<NodeSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeStatus> Ꮡin, ж<NodeStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Capacity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Allocatable != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAllocatable, Ꮡout.ᏑAllocatable);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2;
        }
    }
    if (@in.Conditions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ3.ValueSlot = new slice<NodeCondition>(len(inΔ3.ValueSlot), () => new());
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            (inΔ3.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Addresses != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAddresses, Ꮡout.ᏑAddresses);
        outΔ4.ValueSlot = new slice<NodeAddress>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    @out.DaemonEndpoints = @in.DaemonEndpoints;
    Ꮡin.ᏑNodeInfo.DeepCopyInto(Ꮡout.ᏑNodeInfo);
    if (@in.Images != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑImages, Ꮡout.ᏑImages);
        outΔ5.ValueSlot = new slice<ContainerImage>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    if (@in.VolumesInUse != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑVolumesInUse, Ꮡout.ᏑVolumesInUse);
        outΔ6.ValueSlot = new slice<UniqueVolumeName>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.VolumesAttached != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑVolumesAttached, Ꮡout.ᏑVolumesAttached);
        outΔ7.ValueSlot = new slice<AttachedVolume>(len(inΔ7.ValueSlot));
        copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
    }
    if (@in.Config != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑConfig, Ꮡout.ᏑConfig);
        outΔ8.ValueSlot = @new<NodeConfigStatus>();
        (inΔ8.ValueSlot).DeepCopyInto(outΔ8.ValueSlot);
    }
    if (@in.RuntimeHandlers != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑRuntimeHandlers, Ꮡout.ᏑRuntimeHandlers);
        outΔ9.ValueSlot = new slice<NodeRuntimeHandler>(len(inΔ9.ValueSlot));
        foreach (var i in range(len(inΔ9.ValueSlot))) {
            Ꮡ((inΔ9.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ9.ValueSlot), i));
        }
    }
    if (@in.Features != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑFeatures, Ꮡout.ᏑFeatures);
        outΔ10.ValueSlot = @new<NodeFeatures>();
        (inΔ10.ValueSlot).DeepCopyInto(outΔ10.ValueSlot);
    }
    if (@in.DeclaredFeatures != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑDeclaredFeatures, Ꮡout.ᏑDeclaredFeatures);
        outΔ11.ValueSlot = new slice<@string>(len(inΔ11.ValueSlot));
        copy(outΔ11.ValueSlot, inΔ11.ValueSlot);
    }
    return;
}

internal static ж<NodeStatus> DeepCopy⁔(/*this*/ ж<NodeStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSwapStatus> Ꮡin, ж<NodeSwapStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Capacity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<NodeSwapStatus> DeepCopy⁔(/*this*/ ж<NodeSwapStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSwapStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NodeSystemInfo> Ꮡin, ж<NodeSystemInfo> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Swap != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSwap, Ꮡout.ᏑSwap);
        outΔ1.ValueSlot = @new<NodeSwapStatus>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.RunningInUserNamespace != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRunningInUserNamespace, Ꮡout.ᏑRunningInUserNamespace);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<NodeSystemInfo> DeepCopy⁔(/*this*/ ж<NodeSystemInfo> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NodeSystemInfo>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ObjectFieldSelector @in, ж<ObjectFieldSelector> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ObjectFieldSelector> DeepCopy⁔(/*this*/ ж<ObjectFieldSelector> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectFieldSelector>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ObjectReference @in, ж<ObjectReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ObjectReference> DeepCopy⁔(/*this*/ ж<ObjectReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ObjectReference> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ObjectReferenceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolume> Ꮡin, ж<PersistentVolume> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PersistentVolume> DeepCopy⁔(/*this*/ ж<PersistentVolume> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolume>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PersistentVolume> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PersistentVolumeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeClaim> Ꮡin, ж<PersistentVolumeClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PersistentVolumeClaim> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PersistentVolumeClaim> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PersistentVolumeClaimжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PersistentVolumeClaimCondition @in, ж<PersistentVolumeClaimCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastProbeTime.DeepCopyInto(Ꮡout.ᏑLastProbeTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<PersistentVolumeClaimCondition> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeClaimList> Ꮡin, ж<PersistentVolumeClaimList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PersistentVolumeClaim>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PersistentVolumeClaimList> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PersistentVolumeClaimList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PersistentVolumeClaimListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeClaimSpec> Ꮡin, ж<PersistentVolumeClaimSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AccessModes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAccessModes, Ꮡout.ᏑAccessModes);
        outΔ1.ValueSlot = new slice<PersistentVolumeAccessMode>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    Ꮡin.ᏑResources.DeepCopyInto(Ꮡout.ᏑResources);
    if (@in.StorageClassName != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑStorageClassName, Ꮡout.ᏑStorageClassName);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.VolumeMode != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑVolumeMode, Ꮡout.ᏑVolumeMode);
        outΔ4.ValueSlot = @new<PersistentVolumeMode>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.DataSource != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑDataSource, Ꮡout.ᏑDataSource);
        outΔ5.ValueSlot = @new<TypedLocalObjectReference>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.DataSourceRef != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑDataSourceRef, Ꮡout.ᏑDataSourceRef);
        outΔ6.ValueSlot = @new<TypedObjectReference>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.VolumeAttributesClassName != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑVolumeAttributesClassName, Ꮡout.ᏑVolumeAttributesClassName);
        outΔ7.ValueSlot = @new<@string>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<PersistentVolumeClaimSpec> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeClaimStatus> Ꮡin, ж<PersistentVolumeClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AccessModes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAccessModes, Ꮡout.ᏑAccessModes);
        outΔ1.ValueSlot = new slice<PersistentVolumeAccessMode>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Capacity != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Conditions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ3.ValueSlot = new slice<PersistentVolumeClaimCondition>(len(inΔ3.ValueSlot), () => new());
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            (inΔ3.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.AllocatedResources != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAllocatedResources, Ꮡout.ᏑAllocatedResources);
        outΔ4.ValueSlot = new ResourceList(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ4.ValueSlot)[key] = evalᴛ2;
        }
    }
    if (@in.AllocatedResourceStatuses != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑAllocatedResourceStatuses, Ꮡout.ᏑAllocatedResourceStatuses);
        outΔ5.ValueSlot = new map<ResourceName, ClaimResourceStatus>(len(inΔ5.ValueSlot));
        foreach (var (key, val) in inΔ5.ValueSlot) {
            (outΔ5.ValueSlot)[key] = val;
        }
    }
    if (@in.CurrentVolumeAttributesClassName != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑCurrentVolumeAttributesClassName, Ꮡout.ᏑCurrentVolumeAttributesClassName);
        outΔ6.ValueSlot = @new<@string>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.ModifyVolumeStatus != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑModifyVolumeStatus, Ꮡout.ᏑModifyVolumeStatus);
        outΔ7.ValueSlot = @new<ModifyVolumeStatus>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.HealthStatus != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑHealthStatus, Ꮡout.ᏑHealthStatus);
        outΔ8.ValueSlot = @new<VolumeHealthStatus>();
        (inΔ8.ValueSlot).DeepCopyInto(outΔ8.ValueSlot);
    }
    return;
}

internal static ж<PersistentVolumeClaimStatus> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeClaimTemplate> Ꮡin, ж<PersistentVolumeClaimTemplate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<PersistentVolumeClaimTemplate> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimTemplate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimTemplate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PersistentVolumeClaimVolumeSource @in, ж<PersistentVolumeClaimVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PersistentVolumeClaimVolumeSource> DeepCopy⁔(/*this*/ ж<PersistentVolumeClaimVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeClaimVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeList> Ꮡin, ж<PersistentVolumeList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PersistentVolume>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PersistentVolumeList> DeepCopy⁔(/*this*/ ж<PersistentVolumeList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PersistentVolumeList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PersistentVolumeListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeSource> Ꮡin, ж<PersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.GCEPersistentDisk != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑGCEPersistentDisk, Ꮡout.ᏑGCEPersistentDisk);
        outΔ1.ValueSlot = @new<GCEPersistentDiskVolumeSource>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.AWSElasticBlockStore != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAWSElasticBlockStore, Ꮡout.ᏑAWSElasticBlockStore);
        outΔ2.ValueSlot = @new<AWSElasticBlockStoreVolumeSource>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.HostPath != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑHostPath, Ꮡout.ᏑHostPath);
        outΔ3.ValueSlot = @new<HostPathVolumeSource>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.Glusterfs != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑGlusterfs, Ꮡout.ᏑGlusterfs);
        outΔ4.ValueSlot = @new<GlusterfsPersistentVolumeSource>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.NFS != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑNFS, Ꮡout.ᏑNFS);
        outΔ5.ValueSlot = @new<NFSVolumeSource>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.RBD != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑRBD, Ꮡout.ᏑRBD);
        outΔ6.ValueSlot = @new<RBDPersistentVolumeSource>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.ISCSI != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑISCSI, Ꮡout.ᏑISCSI);
        outΔ7.ValueSlot = @new<ISCSIPersistentVolumeSource>();
        (inΔ7.ValueSlot).DeepCopyInto(outΔ7.ValueSlot);
    }
    if (@in.Cinder != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑCinder, Ꮡout.ᏑCinder);
        outΔ8.ValueSlot = @new<CinderPersistentVolumeSource>();
        (inΔ8.ValueSlot).DeepCopyInto(outΔ8.ValueSlot);
    }
    if (@in.CephFS != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑCephFS, Ꮡout.ᏑCephFS);
        outΔ9.ValueSlot = @new<CephFSPersistentVolumeSource>();
        (inΔ9.ValueSlot).DeepCopyInto(outΔ9.ValueSlot);
    }
    if (@in.FC != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑFC, Ꮡout.ᏑFC);
        outΔ10.ValueSlot = @new<FCVolumeSource>();
        (inΔ10.ValueSlot).DeepCopyInto(outΔ10.ValueSlot);
    }
    if (@in.Flocker != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑFlocker, Ꮡout.ᏑFlocker);
        outΔ11.ValueSlot = @new<FlockerVolumeSource>();
        (outΔ11.ValueSlot).Value = (inΔ11.ValueSlot).Value;
    }
    if (@in.FlexVolume != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑFlexVolume, Ꮡout.ᏑFlexVolume);
        outΔ12.ValueSlot = @new<FlexPersistentVolumeSource>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.AzureFile != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑAzureFile, Ꮡout.ᏑAzureFile);
        outΔ13.ValueSlot = @new<AzureFilePersistentVolumeSource>();
        (inΔ13.ValueSlot).DeepCopyInto(outΔ13.ValueSlot);
    }
    if (@in.VsphereVolume != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑVsphereVolume, Ꮡout.ᏑVsphereVolume);
        outΔ14.ValueSlot = @new<VsphereVirtualDiskVolumeSource>();
        (outΔ14.ValueSlot).Value = (inΔ14.ValueSlot).Value;
    }
    if (@in.Quobyte != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑQuobyte, Ꮡout.ᏑQuobyte);
        outΔ15.ValueSlot = @new<QuobyteVolumeSource>();
        (outΔ15.ValueSlot).Value = (inΔ15.ValueSlot).Value;
    }
    if (@in.AzureDisk != nil) {
        var (inΔ16, outΔ16) = (Ꮡin.ᏑAzureDisk, Ꮡout.ᏑAzureDisk);
        outΔ16.ValueSlot = @new<AzureDiskVolumeSource>();
        (inΔ16.ValueSlot).DeepCopyInto(outΔ16.ValueSlot);
    }
    if (@in.PhotonPersistentDisk != nil) {
        var (inΔ17, outΔ17) = (Ꮡin.ᏑPhotonPersistentDisk, Ꮡout.ᏑPhotonPersistentDisk);
        outΔ17.ValueSlot = @new<PhotonPersistentDiskVolumeSource>();
        (outΔ17.ValueSlot).Value = (inΔ17.ValueSlot).Value;
    }
    if (@in.PortworxVolume != nil) {
        var (inΔ18, outΔ18) = (Ꮡin.ᏑPortworxVolume, Ꮡout.ᏑPortworxVolume);
        outΔ18.ValueSlot = @new<PortworxVolumeSource>();
        (outΔ18.ValueSlot).Value = (inΔ18.ValueSlot).Value;
    }
    if (@in.ScaleIO != nil) {
        var (inΔ19, outΔ19) = (Ꮡin.ᏑScaleIO, Ꮡout.ᏑScaleIO);
        outΔ19.ValueSlot = @new<ScaleIOPersistentVolumeSource>();
        (inΔ19.ValueSlot).DeepCopyInto(outΔ19.ValueSlot);
    }
    if (@in.Local != nil) {
        var (inΔ20, outΔ20) = (Ꮡin.ᏑLocal, Ꮡout.ᏑLocal);
        outΔ20.ValueSlot = @new<LocalVolumeSource>();
        (inΔ20.ValueSlot).DeepCopyInto(outΔ20.ValueSlot);
    }
    if (@in.StorageOS != nil) {
        var (inΔ21, outΔ21) = (Ꮡin.ᏑStorageOS, Ꮡout.ᏑStorageOS);
        outΔ21.ValueSlot = @new<StorageOSPersistentVolumeSource>();
        (inΔ21.ValueSlot).DeepCopyInto(outΔ21.ValueSlot);
    }
    if (@in.CSI != nil) {
        var (inΔ22, outΔ22) = (Ꮡin.ᏑCSI, Ꮡout.ᏑCSI);
        outΔ22.ValueSlot = @new<CSIPersistentVolumeSource>();
        (inΔ22.ValueSlot).DeepCopyInto(outΔ22.ValueSlot);
    }
    return;
}

internal static ж<PersistentVolumeSource> DeepCopy⁔(/*this*/ ж<PersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeSpec> Ꮡin, ж<PersistentVolumeSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Capacity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    Ꮡin.ᏑPersistentVolumeSource.DeepCopyInto(Ꮡout.ᏑPersistentVolumeSource);
    if (@in.AccessModes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAccessModes, Ꮡout.ᏑAccessModes);
        outΔ2.ValueSlot = new slice<PersistentVolumeAccessMode>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.ClaimRef != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑClaimRef, Ꮡout.ᏑClaimRef);
        outΔ3.ValueSlot = @new<ObjectReference>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.MountOptions != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑMountOptions, Ꮡout.ᏑMountOptions);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.VolumeMode != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑVolumeMode, Ꮡout.ᏑVolumeMode);
        outΔ5.ValueSlot = @new<PersistentVolumeMode>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.NodeAffinity != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑNodeAffinity, Ꮡout.ᏑNodeAffinity);
        outΔ6.ValueSlot = @new<VolumeNodeAffinity>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.VolumeAttributesClassName != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑVolumeAttributesClassName, Ꮡout.ᏑVolumeAttributesClassName);
        outΔ7.ValueSlot = @new<@string>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<PersistentVolumeSpec> DeepCopy⁔(/*this*/ ж<PersistentVolumeSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PersistentVolumeStatus> Ꮡin, ж<PersistentVolumeStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.LastPhaseTransitionTime != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLastPhaseTransitionTime, Ꮡout.ᏑLastPhaseTransitionTime);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<PersistentVolumeStatus> DeepCopy⁔(/*this*/ ж<PersistentVolumeStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PersistentVolumeStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PhotonPersistentDiskVolumeSource @in, ж<PhotonPersistentDiskVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PhotonPersistentDiskVolumeSource> DeepCopy⁔(/*this*/ ж<PhotonPersistentDiskVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PhotonPersistentDiskVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Pod> Ꮡin, ж<Pod> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Pod> DeepCopy⁔(/*this*/ ж<Pod> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Pod>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Pod> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodAffinity> Ꮡin, ж<PodAffinity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RequiredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequiredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑRequiredDuringSchedulingIgnoredDuringExecution);
        outΔ1.ValueSlot = new slice<PodAffinityTerm>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.PreferredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPreferredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑPreferredDuringSchedulingIgnoredDuringExecution);
        outΔ2.ValueSlot = new slice<WeightedPodAffinityTerm>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodAffinity> DeepCopy⁔(/*this*/ ж<PodAffinity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodAffinity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodAffinityTerm> Ꮡin, ж<PodAffinityTerm> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.LabelSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Namespaces != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNamespaces, Ꮡout.ᏑNamespaces);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.NamespaceSelector != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ3.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.MatchLabelKeys != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑMatchLabelKeys, Ꮡout.ᏑMatchLabelKeys);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.MismatchLabelKeys != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑMismatchLabelKeys, Ꮡout.ᏑMismatchLabelKeys);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    return;
}

internal static ж<PodAffinityTerm> DeepCopy⁔(/*this*/ ж<PodAffinityTerm> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodAffinityTerm>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodAntiAffinity> Ꮡin, ж<PodAntiAffinity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RequiredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequiredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑRequiredDuringSchedulingIgnoredDuringExecution);
        outΔ1.ValueSlot = new slice<PodAffinityTerm>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.PreferredDuringSchedulingIgnoredDuringExecution != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPreferredDuringSchedulingIgnoredDuringExecution, Ꮡout.ᏑPreferredDuringSchedulingIgnoredDuringExecution);
        outΔ2.ValueSlot = new slice<WeightedPodAffinityTerm>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodAntiAffinity> DeepCopy⁔(/*this*/ ж<PodAntiAffinity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodAntiAffinity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodAttachOptions @in, ж<PodAttachOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<PodAttachOptions> DeepCopy⁔(/*this*/ ж<PodAttachOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodAttachOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodAttachOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodAttachOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodCertificateProjection> Ꮡin, ж<PodCertificateProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MaxExpirationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMaxExpirationSeconds, Ꮡout.ᏑMaxExpirationSeconds);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.UserAnnotations != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑUserAnnotations, Ꮡout.ᏑUserAnnotations);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.User != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<PodCertificateProjection> DeepCopy⁔(/*this*/ ж<PodCertificateProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCertificateProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodCondition @in, ж<PodCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastProbeTime.DeepCopyInto(Ꮡout.ᏑLastProbeTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<PodCondition> DeepCopy⁔(/*this*/ ж<PodCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodDNSConfig> Ꮡin, ж<PodDNSConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Nameservers != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNameservers, Ꮡout.ᏑNameservers);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Searches != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSearches, Ꮡout.ᏑSearches);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Options != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑOptions, Ꮡout.ᏑOptions);
        outΔ3.ValueSlot = new slice<PodDNSConfigOption>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodDNSConfig> DeepCopy⁔(/*this*/ ж<PodDNSConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDNSConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodDNSConfigOption> Ꮡin, ж<PodDNSConfigOption> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Value != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.of(PodDNSConfigOption.ᏑValue), Ꮡout.of(PodDNSConfigOption.ᏑValue));
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PodDNSConfigOption> DeepCopy⁔(/*this*/ ж<PodDNSConfigOption> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDNSConfigOption>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodExecOptions> Ꮡin, ж<PodExecOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Command != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCommand, Ꮡout.ᏑCommand);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<PodExecOptions> DeepCopy⁔(/*this*/ ж<PodExecOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodExecOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodExecOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodExecOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodExtendedResourceClaimStatus> Ꮡin, ж<PodExtendedResourceClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RequestMappings != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequestMappings, Ꮡout.ᏑRequestMappings);
        outΔ1.ValueSlot = new slice<ContainerExtendedResourceRequest>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<PodExtendedResourceClaimStatus> DeepCopy⁔(/*this*/ ж<PodExtendedResourceClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodExtendedResourceClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodIP @in, ж<PodIP> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PodIP> DeepCopy⁔(/*this*/ ж<PodIP> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodIP>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodList> Ꮡin, ж<PodList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Pod>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodList> DeepCopy⁔(/*this*/ ж<PodList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodLogOptions> Ꮡin, ж<PodLogOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.SinceSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSinceSeconds, Ꮡout.ᏑSinceSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SinceTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSinceTime, Ꮡout.ᏑSinceTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.TailLines != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTailLines, Ꮡout.ᏑTailLines);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.LimitBytes != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑLimitBytes, Ꮡout.ᏑLimitBytes);
        outΔ4.ValueSlot = @new<int64>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.Stream != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑStream, Ꮡout.ᏑStream);
        outΔ5.ValueSlot = @new<@string>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<PodLogOptions> DeepCopy⁔(/*this*/ ж<PodLogOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodLogOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodLogOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodLogOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodOS @in, ж<PodOS> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PodOS> DeepCopy⁔(/*this*/ ж<PodOS> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodOS>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodPortForwardOptions> Ꮡin, ж<PodPortForwardOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<int32>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<PodPortForwardOptions> DeepCopy⁔(/*this*/ ж<PodPortForwardOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodPortForwardOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodPortForwardOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodPortForwardOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodProxyOptions @in, ж<PodProxyOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<PodProxyOptions> DeepCopy⁔(/*this*/ ж<PodProxyOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodProxyOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodProxyOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodProxyOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodReadinessGate @in, ж<PodReadinessGate> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PodReadinessGate> DeepCopy⁔(/*this*/ ж<PodReadinessGate> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodReadinessGate>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodResourceClaim> Ꮡin, ж<PodResourceClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceClaimName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceClaimName, Ꮡout.ᏑResourceClaimName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceClaimTemplateName != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceClaimTemplateName, Ꮡout.ᏑResourceClaimTemplateName);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<PodResourceClaim> DeepCopy⁔(/*this*/ ж<PodResourceClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodResourceClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodResourceClaimStatus> Ꮡin, ж<PodResourceClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceClaimName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceClaimName, Ꮡout.ᏑResourceClaimName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PodResourceClaimStatus> DeepCopy⁔(/*this*/ ж<PodResourceClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodResourceClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodSchedulingGate @in, ж<PodSchedulingGate> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PodSchedulingGate> DeepCopy⁔(/*this*/ ж<PodSchedulingGate> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodSchedulingGate>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodSchedulingGroup> Ꮡin, ж<PodSchedulingGroup> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodGroupName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodGroupName, Ꮡout.ᏑPodGroupName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PodSchedulingGroup> DeepCopy⁔(/*this*/ ж<PodSchedulingGroup> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodSchedulingGroup>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodSecurityContext> Ꮡin, ж<PodSecurityContext> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SELinuxOptions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSELinuxOptions, Ꮡout.ᏑSELinuxOptions);
        outΔ1.ValueSlot = @new<SELinuxOptions>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.WindowsOptions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑWindowsOptions, Ꮡout.ᏑWindowsOptions);
        outΔ2.ValueSlot = @new<WindowsSecurityContextOptions>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.RunAsUser != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑRunAsUser, Ꮡout.ᏑRunAsUser);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.RunAsGroup != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRunAsGroup, Ꮡout.ᏑRunAsGroup);
        outΔ4.ValueSlot = @new<int64>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.RunAsNonRoot != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑRunAsNonRoot, Ꮡout.ᏑRunAsNonRoot);
        outΔ5.ValueSlot = @new<bool>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.SupplementalGroups != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSupplementalGroups, Ꮡout.ᏑSupplementalGroups);
        outΔ6.ValueSlot = new slice<int64>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.SupplementalGroupsPolicy != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑSupplementalGroupsPolicy, Ꮡout.ᏑSupplementalGroupsPolicy);
        outΔ7.ValueSlot = @new<SupplementalGroupsPolicy>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.FSGroup != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑFSGroup, Ꮡout.ᏑFSGroup);
        outΔ8.ValueSlot = @new<int64>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.Sysctls != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑSysctls, Ꮡout.ᏑSysctls);
        outΔ9.ValueSlot = new slice<Sysctl>(len(inΔ9.ValueSlot));
        copy(outΔ9.ValueSlot, inΔ9.ValueSlot);
    }
    if (@in.FSGroupChangePolicy != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑFSGroupChangePolicy, Ꮡout.ᏑFSGroupChangePolicy);
        outΔ10.ValueSlot = @new<PodFSGroupChangePolicy>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    if (@in.SeccompProfile != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑSeccompProfile, Ꮡout.ᏑSeccompProfile);
        outΔ11.ValueSlot = @new<SeccompProfile>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.AppArmorProfile != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑAppArmorProfile, Ꮡout.ᏑAppArmorProfile);
        outΔ12.ValueSlot = @new<AppArmorProfile>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.SELinuxChangePolicy != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑSELinuxChangePolicy, Ꮡout.ᏑSELinuxChangePolicy);
        outΔ13.ValueSlot = @new<PodSELinuxChangePolicy>();
        (outΔ13.ValueSlot).Value = (inΔ13.ValueSlot).Value;
    }
    return;
}

internal static ж<PodSecurityContext> DeepCopy⁔(/*this*/ ж<PodSecurityContext> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodSecurityContext>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodSignature> Ꮡin, ж<PodSignature> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodController != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodController, Ꮡout.ᏑPodController);
        outΔ1.ValueSlot = @new<metav1.OwnerReference>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<PodSignature> DeepCopy⁔(/*this*/ ж<PodSignature> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodSignature>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodSpec> Ꮡin, ж<PodSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Volumes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVolumes, Ꮡout.ᏑVolumes);
        outΔ1.ValueSlot = new slice<Volume>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.InitContainers != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑInitContainers, Ꮡout.ᏑInitContainers);
        outΔ2.ValueSlot = new slice<Container>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Containers != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑContainers, Ꮡout.ᏑContainers);
        outΔ3.ValueSlot = new slice<Container>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.EphemeralContainers != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑEphemeralContainers, Ꮡout.ᏑEphemeralContainers);
        outΔ4.ValueSlot = new slice<EphemeralContainer>(len(inΔ4.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.TerminationGracePeriodSeconds != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑTerminationGracePeriodSeconds, Ꮡout.ᏑTerminationGracePeriodSeconds);
        outΔ5.ValueSlot = @new<int64>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.ActiveDeadlineSeconds != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑActiveDeadlineSeconds, Ꮡout.ᏑActiveDeadlineSeconds);
        outΔ6.ValueSlot = @new<int64>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.NodeSelector != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ7.ValueSlot = new map<@string, @string>(len(inΔ7.ValueSlot));
        foreach (var (key, val) in inΔ7.ValueSlot) {
            (outΔ7.ValueSlot)[key] = val;
        }
    }
    if (@in.AutomountServiceAccountToken != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑAutomountServiceAccountToken, Ꮡout.ᏑAutomountServiceAccountToken);
        outΔ8.ValueSlot = @new<bool>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.ShareProcessNamespace != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑShareProcessNamespace, Ꮡout.ᏑShareProcessNamespace);
        outΔ9.ValueSlot = @new<bool>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.SecurityContext != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑSecurityContext, Ꮡout.ᏑSecurityContext);
        outΔ10.ValueSlot = @new<PodSecurityContext>();
        (inΔ10.ValueSlot).DeepCopyInto(outΔ10.ValueSlot);
    }
    if (@in.ImagePullSecrets != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑImagePullSecrets, Ꮡout.ᏑImagePullSecrets);
        outΔ11.ValueSlot = new slice<LocalObjectReference>(len(inΔ11.ValueSlot));
        copy(outΔ11.ValueSlot, inΔ11.ValueSlot);
    }
    if (@in.Affinity != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑAffinity, Ꮡout.ᏑAffinity);
        outΔ12.ValueSlot = @new<Affinity>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.Tolerations != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑTolerations, Ꮡout.ᏑTolerations);
        outΔ13.ValueSlot = new slice<Toleration>(len(inΔ13.ValueSlot));
        foreach (var i in range(len(inΔ13.ValueSlot))) {
            Ꮡ((inΔ13.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ13.ValueSlot), i));
        }
    }
    if (@in.HostAliases != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑHostAliases, Ꮡout.ᏑHostAliases);
        outΔ14.ValueSlot = new slice<HostAlias>(len(inΔ14.ValueSlot));
        foreach (var i in range(len(inΔ14.ValueSlot))) {
            Ꮡ((inΔ14.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ14.ValueSlot), i));
        }
    }
    if (@in.Priority != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ15.ValueSlot = @new<int32>();
        (outΔ15.ValueSlot).Value = (inΔ15.ValueSlot).Value;
    }
    if (@in.DNSConfig != nil) {
        var (inΔ16, outΔ16) = (Ꮡin.ᏑDNSConfig, Ꮡout.ᏑDNSConfig);
        outΔ16.ValueSlot = @new<PodDNSConfig>();
        (inΔ16.ValueSlot).DeepCopyInto(outΔ16.ValueSlot);
    }
    if (@in.ReadinessGates != nil) {
        var (inΔ17, outΔ17) = (Ꮡin.ᏑReadinessGates, Ꮡout.ᏑReadinessGates);
        outΔ17.ValueSlot = new slice<PodReadinessGate>(len(inΔ17.ValueSlot));
        copy(outΔ17.ValueSlot, inΔ17.ValueSlot);
    }
    if (@in.RuntimeClassName != nil) {
        var (inΔ18, outΔ18) = (Ꮡin.ᏑRuntimeClassName, Ꮡout.ᏑRuntimeClassName);
        outΔ18.ValueSlot = @new<@string>();
        (outΔ18.ValueSlot).Value = (inΔ18.ValueSlot).Value;
    }
    if (@in.EnableServiceLinks != nil) {
        var (inΔ19, outΔ19) = (Ꮡin.ᏑEnableServiceLinks, Ꮡout.ᏑEnableServiceLinks);
        outΔ19.ValueSlot = @new<bool>();
        (outΔ19.ValueSlot).Value = (inΔ19.ValueSlot).Value;
    }
    if (@in.PreemptionPolicy != nil) {
        var (inΔ20, outΔ20) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ20.ValueSlot = @new<PreemptionPolicy>();
        (outΔ20.ValueSlot).Value = (inΔ20.ValueSlot).Value;
    }
    if (@in.Overhead != nil) {
        var (inΔ21, outΔ21) = (Ꮡin.ᏑOverhead, Ꮡout.ᏑOverhead);
        outΔ21.ValueSlot = new ResourceList(len(inΔ21.ValueSlot));
        foreach (var (key, val) in inΔ21.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ21.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.TopologySpreadConstraints != nil) {
        var (inΔ22, outΔ22) = (Ꮡin.ᏑTopologySpreadConstraints, Ꮡout.ᏑTopologySpreadConstraints);
        outΔ22.ValueSlot = new slice<TopologySpreadConstraint>(len(inΔ22.ValueSlot));
        foreach (var i in range(len(inΔ22.ValueSlot))) {
            Ꮡ((inΔ22.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ22.ValueSlot), i));
        }
    }
    if (@in.SetHostnameAsFQDN != nil) {
        var (inΔ23, outΔ23) = (Ꮡin.ᏑSetHostnameAsFQDN, Ꮡout.ᏑSetHostnameAsFQDN);
        outΔ23.ValueSlot = @new<bool>();
        (outΔ23.ValueSlot).Value = (inΔ23.ValueSlot).Value;
    }
    if (@in.OS != nil) {
        var (inΔ24, outΔ24) = (Ꮡin.ᏑOS, Ꮡout.ᏑOS);
        outΔ24.ValueSlot = @new<PodOS>();
        (outΔ24.ValueSlot).Value = (inΔ24.ValueSlot).Value;
    }
    if (@in.HostUsers != nil) {
        var (inΔ25, outΔ25) = (Ꮡin.ᏑHostUsers, Ꮡout.ᏑHostUsers);
        outΔ25.ValueSlot = @new<bool>();
        (outΔ25.ValueSlot).Value = (inΔ25.ValueSlot).Value;
    }
    if (@in.SchedulingGates != nil) {
        var (inΔ26, outΔ26) = (Ꮡin.ᏑSchedulingGates, Ꮡout.ᏑSchedulingGates);
        outΔ26.ValueSlot = new slice<PodSchedulingGate>(len(inΔ26.ValueSlot));
        copy(outΔ26.ValueSlot, inΔ26.ValueSlot);
    }
    if (@in.ResourceClaims != nil) {
        var (inΔ27, outΔ27) = (Ꮡin.ᏑResourceClaims, Ꮡout.ᏑResourceClaims);
        outΔ27.ValueSlot = new slice<PodResourceClaim>(len(inΔ27.ValueSlot));
        foreach (var i in range(len(inΔ27.ValueSlot))) {
            Ꮡ((inΔ27.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ27.ValueSlot), i));
        }
    }
    if (@in.Resources != nil) {
        var (inΔ28, outΔ28) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ28.ValueSlot = @new<ResourceRequirements>();
        (inΔ28.ValueSlot).DeepCopyInto(outΔ28.ValueSlot);
    }
    if (@in.HostnameOverride != nil) {
        var (inΔ29, outΔ29) = (Ꮡin.ᏑHostnameOverride, Ꮡout.ᏑHostnameOverride);
        outΔ29.ValueSlot = @new<@string>();
        (outΔ29.ValueSlot).Value = (inΔ29.ValueSlot).Value;
    }
    if (@in.SchedulingGroup != nil) {
        var (inΔ30, outΔ30) = (Ꮡin.ᏑSchedulingGroup, Ꮡout.ᏑSchedulingGroup);
        outΔ30.ValueSlot = @new<PodSchedulingGroup>();
        (inΔ30.ValueSlot).DeepCopyInto(outΔ30.ValueSlot);
    }
    if (@in.EvictionResponders != nil) {
        var (inΔ31, outΔ31) = (Ꮡin.ᏑEvictionResponders, Ꮡout.ᏑEvictionResponders);
        outΔ31.ValueSlot = new slice<EvictionResponder>(len(inΔ31.ValueSlot));
        foreach (var i in range(len(inΔ31.ValueSlot))) {
            Ꮡ((inΔ31.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ31.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodSpec> DeepCopy⁔(/*this*/ ж<PodSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodStatus> Ꮡin, ж<PodStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<PodCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.HostIPs != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑHostIPs, Ꮡout.ᏑHostIPs);
        outΔ2.ValueSlot = new slice<HostIP>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.PodIPs != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPodIPs, Ꮡout.ᏑPodIPs);
        outΔ3.ValueSlot = new slice<PodIP>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.StartTime != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑStartTime, Ꮡout.ᏑStartTime);
        outΔ4.ValueSlot = (inΔ4.ValueSlot).DeepCopy();
    }
    if (@in.InitContainerStatuses != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑInitContainerStatuses, Ꮡout.ᏑInitContainerStatuses);
        outΔ5.ValueSlot = new slice<ContainerStatus>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    if (@in.ContainerStatuses != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑContainerStatuses, Ꮡout.ᏑContainerStatuses);
        outΔ6.ValueSlot = new slice<ContainerStatus>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    if (@in.EphemeralContainerStatuses != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑEphemeralContainerStatuses, Ꮡout.ᏑEphemeralContainerStatuses);
        outΔ7.ValueSlot = new slice<ContainerStatus>(len(inΔ7.ValueSlot));
        foreach (var i in range(len(inΔ7.ValueSlot))) {
            Ꮡ((inΔ7.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ7.ValueSlot), i));
        }
    }
    if (@in.ResourceClaimStatuses != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑResourceClaimStatuses, Ꮡout.ᏑResourceClaimStatuses);
        outΔ8.ValueSlot = new slice<PodResourceClaimStatus>(len(inΔ8.ValueSlot));
        foreach (var i in range(len(inΔ8.ValueSlot))) {
            Ꮡ((inΔ8.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ8.ValueSlot), i));
        }
    }
    if (@in.ExtendedResourceClaimStatus != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑExtendedResourceClaimStatus, Ꮡout.ᏑExtendedResourceClaimStatus);
        outΔ9.ValueSlot = @new<PodExtendedResourceClaimStatus>();
        (inΔ9.ValueSlot).DeepCopyInto(outΔ9.ValueSlot);
    }
    if (@in.AllocatedResources != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑAllocatedResources, Ꮡout.ᏑAllocatedResources);
        outΔ10.ValueSlot = new ResourceList(len(inΔ10.ValueSlot));
        foreach (var (key, val) in inΔ10.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ10.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Resources != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ11.ValueSlot = @new<ResourceRequirements>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.NodeAllocatableResourceClaimStatuses != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑNodeAllocatableResourceClaimStatuses, Ꮡout.ᏑNodeAllocatableResourceClaimStatuses);
        outΔ12.ValueSlot = new slice<NodeAllocatableResourceClaimStatus>(len(inΔ12.ValueSlot));
        foreach (var i in range(len(inΔ12.ValueSlot))) {
            Ꮡ((inΔ12.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ12.ValueSlot), i));
        }
    }
    if (@in.VolumeHealth != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑVolumeHealth, Ꮡout.ᏑVolumeHealth);
        outΔ13.ValueSlot = new slice<PodVolumeHealth>(len(inΔ13.ValueSlot), () => new());
        foreach (var i in range(len(inΔ13.ValueSlot))) {
            Ꮡ((inΔ13.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ13.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodStatus> DeepCopy⁔(/*this*/ ж<PodStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodTemplate> Ꮡin, ж<PodTemplate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    return;
}

internal static ж<PodTemplate> DeepCopy⁔(/*this*/ ж<PodTemplate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodTemplate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodTemplate> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodTemplateжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodTemplateList> Ꮡin, ж<PodTemplateList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PodTemplate>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodTemplateList> DeepCopy⁔(/*this*/ ж<PodTemplateList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodTemplateList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodTemplateList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodTemplateListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodTemplateSpec> Ꮡin, ж<PodTemplateSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<PodTemplateSpec> DeepCopy⁔(/*this*/ ж<PodTemplateSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodTemplateSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodVolumeHealth> Ꮡin, ж<PodVolumeHealth> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HealthConditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHealthConditions, Ꮡout.ᏑHealthConditions);
        outΔ1.ValueSlot = new slice<VolumeHealthCondition>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<PodVolumeHealth> DeepCopy⁔(/*this*/ ж<PodVolumeHealth> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodVolumeHealth>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PortStatus> Ꮡin, ж<PortStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Error != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑError, Ꮡout.ᏑError);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PortStatus> DeepCopy⁔(/*this*/ ж<PortStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PortStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PortworxVolumeSource @in, ж<PortworxVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PortworxVolumeSource> DeepCopy⁔(/*this*/ ж<PortworxVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PortworxVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Preconditions> Ꮡin, ж<Preconditions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.UID != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑUID, Ꮡout.ᏑUID);
        outΔ1.ValueSlot = @new<types.UID>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<Preconditions> DeepCopy⁔(/*this*/ ж<Preconditions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Preconditions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PreferAvoidPodsEntry> Ꮡin, ж<PreferAvoidPodsEntry> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPodSignature.DeepCopyInto(Ꮡout.ᏑPodSignature);
    @in.EvictionTime.DeepCopyInto(Ꮡout.ᏑEvictionTime);
    return;
}

internal static ж<PreferAvoidPodsEntry> DeepCopy⁔(/*this*/ ж<PreferAvoidPodsEntry> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PreferAvoidPodsEntry>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PreferredSchedulingTerm> Ꮡin, ж<PreferredSchedulingTerm> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPreference.DeepCopyInto(Ꮡout.ᏑPreference);
    return;
}

internal static ж<PreferredSchedulingTerm> DeepCopy⁔(/*this*/ ж<PreferredSchedulingTerm> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PreferredSchedulingTerm>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Probe> Ꮡin, ж<Probe> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑProbeHandler.DeepCopyInto(Ꮡout.ᏑProbeHandler);
    if (@in.TerminationGracePeriodSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTerminationGracePeriodSeconds, Ꮡout.ᏑTerminationGracePeriodSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<Probe> DeepCopy⁔(/*this*/ ж<Probe> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Probe>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ProbeHandler> Ꮡin, ж<ProbeHandler> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Exec != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExec, Ꮡout.ᏑExec);
        outΔ1.ValueSlot = @new<ExecAction>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.HTTPGet != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑHTTPGet, Ꮡout.ᏑHTTPGet);
        outΔ2.ValueSlot = @new<HTTPGetAction>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.TCPSocket != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTCPSocket, Ꮡout.ᏑTCPSocket);
        outΔ3.ValueSlot = @new<TCPSocketAction>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.GRPC != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑGRPC, Ꮡout.ᏑGRPC);
        outΔ4.ValueSlot = @new<GRPCAction>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    return;
}

internal static ж<ProbeHandler> DeepCopy⁔(/*this*/ ж<ProbeHandler> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ProbeHandler>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ProjectedVolumeSource> Ꮡin, ж<ProjectedVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Sources != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSources, Ꮡout.ᏑSources);
        outΔ1.ValueSlot = new slice<VolumeProjection>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.DefaultMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDefaultMode, Ꮡout.ᏑDefaultMode);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.DefaultUser != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDefaultUser, Ꮡout.ᏑDefaultUser);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<ProjectedVolumeSource> DeepCopy⁔(/*this*/ ж<ProjectedVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ProjectedVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref QuobyteVolumeSource @in, ж<QuobyteVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<QuobyteVolumeSource> DeepCopy⁔(/*this*/ ж<QuobyteVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<QuobyteVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RBDPersistentVolumeSource> Ꮡin, ж<RBDPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CephMonitors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCephMonitors, Ꮡout.ᏑCephMonitors);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<SecretReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<RBDPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<RBDPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RBDPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RBDVolumeSource> Ꮡin, ж<RBDVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CephMonitors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCephMonitors, Ꮡout.ᏑCephMonitors);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.SecretRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ2.ValueSlot = @new<LocalObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<RBDVolumeSource> DeepCopy⁔(/*this*/ ж<RBDVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RBDVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RangeAllocation> Ꮡin, ж<RangeAllocation> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Data != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑData, Ꮡout.ᏑData);
        outΔ1.ValueSlot = new slice<byte>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<RangeAllocation> DeepCopy⁔(/*this*/ ж<RangeAllocation> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RangeAllocation>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RangeAllocation> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RangeAllocationжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicationController> Ꮡin, ж<ReplicationController> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ReplicationController> DeepCopy⁔(/*this*/ ж<ReplicationController> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicationController>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ReplicationController> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ReplicationControllerжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ReplicationControllerCondition @in, ж<ReplicationControllerCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<ReplicationControllerCondition> DeepCopy⁔(/*this*/ ж<ReplicationControllerCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicationControllerCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicationControllerList> Ꮡin, ж<ReplicationControllerList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ReplicationController>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ReplicationControllerList> DeepCopy⁔(/*this*/ ж<ReplicationControllerList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicationControllerList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ReplicationControllerList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ReplicationControllerListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicationControllerSpec> Ꮡin, ж<ReplicationControllerSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Replicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReplicas, Ꮡout.ᏑReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.Template != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTemplate, Ꮡout.ᏑTemplate);
        outΔ3.ValueSlot = @new<PodTemplateSpec>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<ReplicationControllerSpec> DeepCopy⁔(/*this*/ ж<ReplicationControllerSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicationControllerSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicationControllerStatus> Ꮡin, ж<ReplicationControllerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<ReplicationControllerCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ReplicationControllerStatus> DeepCopy⁔(/*this*/ ж<ReplicationControllerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicationControllerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ResourceClaim @in, ж<ResourceClaim> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ResourceClaim> DeepCopy⁔(/*this*/ ж<ResourceClaim> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceClaim>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ResourceFieldSelector @in, ж<ResourceFieldSelector> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Divisor = @in.Divisor.DeepCopy();
    return;
}

internal static ж<ResourceFieldSelector> DeepCopy⁔(/*this*/ ж<ResourceFieldSelector> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceFieldSelector>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceHealth> Ꮡin, ж<ResourceHealth> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Message != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMessage, Ꮡout.ᏑMessage);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ResourceHealth> DeepCopy⁔(/*this*/ ж<ResourceHealth> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceHealth>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ResourceList @inʗp, ж<ResourceList> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();
    ref var @in = ref heap(@inʗp, out var Ꮡin);

    {
        var inΔ1 = Ꮡin;
        @out = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (@out)[key] = evalᴛ1;
        }
        return;
    }
}

internal static ResourceList DeepCopy⁔(/*this*/ ResourceList @in) {
    if (@in == nil) {
        return default;
    }
    var @out = @new<ResourceList>();
    @in.DeepCopyInto(@out);
    return @out.ValueSlot;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceQuota> Ꮡin, ж<ResourceQuota> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ResourceQuota> DeepCopy⁔(/*this*/ ж<ResourceQuota> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceQuota>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceQuota> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceQuotaжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceQuotaList> Ꮡin, ж<ResourceQuotaList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ResourceQuota>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceQuotaList> DeepCopy⁔(/*this*/ ж<ResourceQuotaList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceQuotaList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ResourceQuotaList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ResourceQuotaListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceQuotaSpec> Ꮡin, ж<ResourceQuotaSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Hard != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHard, Ꮡout.ᏑHard);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Scopes != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑScopes, Ꮡout.ᏑScopes);
        outΔ2.ValueSlot = new slice<ResourceQuotaScope>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.ScopeSelector != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑScopeSelector, Ꮡout.ᏑScopeSelector);
        outΔ3.ValueSlot = @new<ScopeSelector>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<ResourceQuotaSpec> DeepCopy⁔(/*this*/ ж<ResourceQuotaSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceQuotaSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceQuotaStatus> Ꮡin, ж<ResourceQuotaStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Hard != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHard, Ꮡout.ᏑHard);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Used != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑUsed, Ꮡout.ᏑUsed);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2;
        }
    }
    return;
}

internal static ж<ResourceQuotaStatus> DeepCopy⁔(/*this*/ ж<ResourceQuotaStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceQuotaStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceRequirements> Ꮡin, ж<ResourceRequirements> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Limits != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLimits, Ꮡout.ᏑLimits);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Requests != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2;
        }
    }
    if (@in.Claims != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑClaims, Ꮡout.ᏑClaims);
        outΔ3.ValueSlot = new slice<ResourceClaim>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<ResourceRequirements> DeepCopy⁔(/*this*/ ж<ResourceRequirements> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceRequirements>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceStatus> Ꮡin, ж<ResourceStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Resources != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ1.ValueSlot = new slice<ResourceHealth>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ResourceStatus> DeepCopy⁔(/*this*/ ж<ResourceStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SELinuxOptions @in, ж<SELinuxOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SELinuxOptions> DeepCopy⁔(/*this*/ ж<SELinuxOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SELinuxOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ScaleIOPersistentVolumeSource> Ꮡin, ж<ScaleIOPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<SecretReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ScaleIOPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<ScaleIOPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleIOPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ScaleIOVolumeSource> Ꮡin, ж<ScaleIOVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<LocalObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<ScaleIOVolumeSource> DeepCopy⁔(/*this*/ ж<ScaleIOVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleIOVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ScopeSelector> Ꮡin, ж<ScopeSelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MatchExpressions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMatchExpressions, Ꮡout.ᏑMatchExpressions);
        outΔ1.ValueSlot = new slice<ScopedResourceSelectorRequirement>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ScopeSelector> DeepCopy⁔(/*this*/ ж<ScopeSelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScopeSelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ScopedResourceSelectorRequirement> Ꮡin, ж<ScopedResourceSelectorRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ScopedResourceSelectorRequirement> DeepCopy⁔(/*this*/ ж<ScopedResourceSelectorRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScopedResourceSelectorRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SeccompProfile> Ꮡin, ж<SeccompProfile> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.LocalhostProfile != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLocalhostProfile, Ꮡout.ᏑLocalhostProfile);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<SeccompProfile> DeepCopy⁔(/*this*/ ж<SeccompProfile> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SeccompProfile>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Secret> Ꮡin, ж<Secret> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Immutable != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑImmutable, Ꮡout.ᏑImmutable);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Data != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑData, Ꮡout.ᏑData);
        outΔ2.ValueSlot = new map<@string, slice<byte>>(len(inΔ2.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ2.ValueSlot) {
            ref var val = ref heap<slice<byte>>(out var Ꮡval);
            val = vᴛ1;

            ref var outVal = ref heap<slice<byte>>(out var ᏑoutVal);
            if (val == nil) {
                (outΔ2.ValueSlot)[key] = default;
            } else {
                var (inΔ3, outΔ3) = (Ꮡval, ᏑoutVal);
                outΔ3.ValueSlot = new slice<byte>(len(inΔ3.ValueSlot));
                copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
            }
            (outΔ2.ValueSlot)[key] = outVal;
        }
    }
    if (@in.StringData != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑStringData, Ꮡout.ᏑStringData);
        outΔ4.ValueSlot = new map<@string, @string>(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            (outΔ4.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<Secret> DeepCopy⁔(/*this*/ ж<Secret> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Secret>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Secret> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SecretжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecretEnvSource> Ꮡin, ж<SecretEnvSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Optional != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<SecretEnvSource> DeepCopy⁔(/*this*/ ж<SecretEnvSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretEnvSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecretKeySelector> Ꮡin, ж<SecretKeySelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Optional != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<SecretKeySelector> DeepCopy⁔(/*this*/ ж<SecretKeySelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretKeySelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecretList> Ꮡin, ж<SecretList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Secret>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<SecretList> DeepCopy⁔(/*this*/ ж<SecretList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SecretList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SecretListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecretProjection> Ꮡin, ж<SecretProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.LocalObjectReference = @in.LocalObjectReference;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<KeyToPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Optional != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<SecretProjection> DeepCopy⁔(/*this*/ ж<SecretProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SecretReference @in, ж<SecretReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SecretReference> DeepCopy⁔(/*this*/ ж<SecretReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecretVolumeSource> Ꮡin, ж<SecretVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<KeyToPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.DefaultMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDefaultMode, Ꮡout.ᏑDefaultMode);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Optional != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑOptional, Ꮡout.ᏑOptional);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.DefaultUser != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDefaultUser, Ꮡout.ᏑDefaultUser);
        outΔ4.ValueSlot = @new<int64>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<SecretVolumeSource> DeepCopy⁔(/*this*/ ж<SecretVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecretVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SecurityContext> Ꮡin, ж<SecurityContext> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Capabilities != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCapabilities, Ꮡout.ᏑCapabilities);
        outΔ1.ValueSlot = @new<Capabilities>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Privileged != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPrivileged, Ꮡout.ᏑPrivileged);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.SELinuxOptions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑSELinuxOptions, Ꮡout.ᏑSELinuxOptions);
        outΔ3.ValueSlot = @new<SELinuxOptions>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.WindowsOptions != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑWindowsOptions, Ꮡout.ᏑWindowsOptions);
        outΔ4.ValueSlot = @new<WindowsSecurityContextOptions>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.RunAsUser != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑRunAsUser, Ꮡout.ᏑRunAsUser);
        outΔ5.ValueSlot = @new<int64>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.RunAsGroup != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑRunAsGroup, Ꮡout.ᏑRunAsGroup);
        outΔ6.ValueSlot = @new<int64>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.RunAsNonRoot != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑRunAsNonRoot, Ꮡout.ᏑRunAsNonRoot);
        outΔ7.ValueSlot = @new<bool>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.ReadOnlyRootFilesystem != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑReadOnlyRootFilesystem, Ꮡout.ᏑReadOnlyRootFilesystem);
        outΔ8.ValueSlot = @new<bool>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.AllowPrivilegeEscalation != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑAllowPrivilegeEscalation, Ꮡout.ᏑAllowPrivilegeEscalation);
        outΔ9.ValueSlot = @new<bool>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.ProcMount != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑProcMount, Ꮡout.ᏑProcMount);
        outΔ10.ValueSlot = @new<ProcMountType>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    if (@in.SeccompProfile != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑSeccompProfile, Ꮡout.ᏑSeccompProfile);
        outΔ11.ValueSlot = @new<SeccompProfile>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.AppArmorProfile != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑAppArmorProfile, Ꮡout.ᏑAppArmorProfile);
        outΔ12.ValueSlot = @new<AppArmorProfile>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    return;
}

internal static ж<SecurityContext> DeepCopy⁔(/*this*/ ж<SecurityContext> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SecurityContext>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SerializedReference @in, ж<SerializedReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    @out.Reference = @in.Reference;
    return;
}

internal static ж<SerializedReference> DeepCopy⁔(/*this*/ ж<SerializedReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SerializedReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<SerializedReference> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new SerializedReferenceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Service> Ꮡin, ж<Service> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Service> DeepCopy⁔(/*this*/ ж<Service> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Service>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Service> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceAccount> Ꮡin, ж<ServiceAccount> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Secrets != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecrets, Ꮡout.ᏑSecrets);
        outΔ1.ValueSlot = new slice<ObjectReference>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ImagePullSecrets != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑImagePullSecrets, Ꮡout.ᏑImagePullSecrets);
        outΔ2.ValueSlot = new slice<LocalObjectReference>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.AutomountServiceAccountToken != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAutomountServiceAccountToken, Ꮡout.ᏑAutomountServiceAccountToken);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<ServiceAccount> DeepCopy⁔(/*this*/ ж<ServiceAccount> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceAccount>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceAccount> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceAccountжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceAccountList> Ꮡin, ж<ServiceAccountList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ServiceAccount>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ServiceAccountList> DeepCopy⁔(/*this*/ ж<ServiceAccountList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceAccountList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceAccountList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceAccountListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceAccountTokenProjection> Ꮡin, ж<ServiceAccountTokenProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ExpirationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExpirationSeconds, Ꮡout.ᏑExpirationSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.User != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑUser, Ꮡout.ᏑUser);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ServiceAccountTokenProjection> DeepCopy⁔(/*this*/ ж<ServiceAccountTokenProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceAccountTokenProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceList> Ꮡin, ж<ServiceList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Service>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ServiceList> DeepCopy⁔(/*this*/ ж<ServiceList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServicePort> Ꮡin, ж<ServicePort> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AppProtocol != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAppProtocol, Ꮡout.ᏑAppProtocol);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    @out.TargetPort = @in.TargetPort;
    return;
}

internal static ж<ServicePort> DeepCopy⁔(/*this*/ ж<ServicePort> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServicePort>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ServiceProxyOptions @in, ж<ServiceProxyOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<ServiceProxyOptions> DeepCopy⁔(/*this*/ ж<ServiceProxyOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceProxyOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ServiceProxyOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ServiceProxyOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceSpec> Ꮡin, ж<ServiceSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<ServicePort>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = new map<@string, @string>(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            (outΔ2.ValueSlot)[key] = val;
        }
    }
    if (@in.ClusterIPs != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑClusterIPs, Ꮡout.ᏑClusterIPs);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.ExternalIPs != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑExternalIPs, Ꮡout.ᏑExternalIPs);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.LoadBalancerSourceRanges != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑLoadBalancerSourceRanges, Ꮡout.ᏑLoadBalancerSourceRanges);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    if (@in.SessionAffinityConfig != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSessionAffinityConfig, Ꮡout.ᏑSessionAffinityConfig);
        outΔ6.ValueSlot = @new<SessionAffinityConfig>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.IPFamilies != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑIPFamilies, Ꮡout.ᏑIPFamilies);
        outΔ7.ValueSlot = new slice<IPFamily>(len(inΔ7.ValueSlot));
        copy(outΔ7.ValueSlot, inΔ7.ValueSlot);
    }
    if (@in.IPFamilyPolicy != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑIPFamilyPolicy, Ꮡout.ᏑIPFamilyPolicy);
        outΔ8.ValueSlot = @new<IPFamilyPolicy>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.AllocateLoadBalancerNodePorts != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑAllocateLoadBalancerNodePorts, Ꮡout.ᏑAllocateLoadBalancerNodePorts);
        outΔ9.ValueSlot = @new<bool>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.LoadBalancerClass != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑLoadBalancerClass, Ꮡout.ᏑLoadBalancerClass);
        outΔ10.ValueSlot = @new<@string>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    if (@in.InternalTrafficPolicy != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑInternalTrafficPolicy, Ꮡout.ᏑInternalTrafficPolicy);
        outΔ11.ValueSlot = @new<ServiceInternalTrafficPolicy>();
        (outΔ11.ValueSlot).Value = (inΔ11.ValueSlot).Value;
    }
    if (@in.TrafficDistribution != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑTrafficDistribution, Ꮡout.ᏑTrafficDistribution);
        outΔ12.ValueSlot = @new<@string>();
        (outΔ12.ValueSlot).Value = (inΔ12.ValueSlot).Value;
    }
    return;
}

internal static ж<ServiceSpec> DeepCopy⁔(/*this*/ ж<ServiceSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ServiceStatus> Ꮡin, ж<ServiceStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑLoadBalancer.DeepCopyInto(Ꮡout.ᏑLoadBalancer);
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<metav1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ServiceStatus> DeepCopy⁔(/*this*/ ж<ServiceStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServiceStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SessionAffinityConfig> Ꮡin, ж<SessionAffinityConfig> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ClientIP != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑClientIP, Ꮡout.ᏑClientIP);
        outΔ1.ValueSlot = @new<ClientIPConfig>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<SessionAffinityConfig> DeepCopy⁔(/*this*/ ж<SessionAffinityConfig> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SessionAffinityConfig>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SleepAction @in, ж<SleepAction> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SleepAction> DeepCopy⁔(/*this*/ ж<SleepAction> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SleepAction>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageOSPersistentVolumeSource> Ꮡin, ж<StorageOSPersistentVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<ObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<StorageOSPersistentVolumeSource> DeepCopy⁔(/*this*/ ж<StorageOSPersistentVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageOSPersistentVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageOSVolumeSource> Ꮡin, ж<StorageOSVolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SecretRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecretRef, Ꮡout.ᏑSecretRef);
        outΔ1.ValueSlot = @new<LocalObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<StorageOSVolumeSource> DeepCopy⁔(/*this*/ ж<StorageOSVolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageOSVolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Sysctl @in, ж<Sysctl> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Sysctl> DeepCopy⁔(/*this*/ ж<Sysctl> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Sysctl>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref TCPSocketAction @in, ж<TCPSocketAction> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Port = @in.Port;
    return;
}

internal static ж<TCPSocketAction> DeepCopy⁔(/*this*/ ж<TCPSocketAction> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TCPSocketAction>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Taint> Ꮡin, ж<Taint> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TimeAdded != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeAdded, Ꮡout.ᏑTimeAdded);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<Taint> DeepCopy⁔(/*this*/ ж<Taint> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Taint>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Toleration> Ꮡin, ж<Toleration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TolerationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTolerationSeconds, Ꮡout.ᏑTolerationSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<Toleration> DeepCopy⁔(/*this*/ ж<Toleration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Toleration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TopologySelectorLabelRequirement> Ꮡin, ж<TopologySelectorLabelRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<TopologySelectorLabelRequirement> DeepCopy⁔(/*this*/ ж<TopologySelectorLabelRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TopologySelectorLabelRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TopologySelectorTerm> Ꮡin, ж<TopologySelectorTerm> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MatchLabelExpressions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMatchLabelExpressions, Ꮡout.ᏑMatchLabelExpressions);
        outΔ1.ValueSlot = new slice<TopologySelectorLabelRequirement>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<TopologySelectorTerm> DeepCopy⁔(/*this*/ ж<TopologySelectorTerm> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TopologySelectorTerm>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TopologySpreadConstraint> Ꮡin, ж<TopologySpreadConstraint> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.LabelSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLabelSelector, Ꮡout.ᏑLabelSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.MinDomains != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMinDomains, Ꮡout.ᏑMinDomains);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.NodeAffinityPolicy != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNodeAffinityPolicy, Ꮡout.ᏑNodeAffinityPolicy);
        outΔ3.ValueSlot = @new<NodeInclusionPolicy>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.NodeTaintsPolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑNodeTaintsPolicy, Ꮡout.ᏑNodeTaintsPolicy);
        outΔ4.ValueSlot = @new<NodeInclusionPolicy>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.MatchLabelKeys != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑMatchLabelKeys, Ꮡout.ᏑMatchLabelKeys);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    return;
}

internal static ж<TopologySpreadConstraint> DeepCopy⁔(/*this*/ ж<TopologySpreadConstraint> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TopologySpreadConstraint>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TypedLocalObjectReference> Ꮡin, ж<TypedLocalObjectReference> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.APIGroup != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAPIGroup, Ꮡout.ᏑAPIGroup);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<TypedLocalObjectReference> DeepCopy⁔(/*this*/ ж<TypedLocalObjectReference> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TypedLocalObjectReference>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TypedObjectReference> Ꮡin, ж<TypedObjectReference> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.APIGroup != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAPIGroup, Ꮡout.ᏑAPIGroup);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Namespace != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNamespace, Ꮡout.ᏑNamespace);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<TypedObjectReference> DeepCopy⁔(/*this*/ ж<TypedObjectReference> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TypedObjectReference>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Volume> Ꮡin, ж<Volume> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑVolumeSource.DeepCopyInto(Ꮡout.ᏑVolumeSource);
    return;
}

internal static ж<Volume> DeepCopy⁔(/*this*/ ж<Volume> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Volume>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref VolumeDevice @in, ж<VolumeDevice> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<VolumeDevice> DeepCopy⁔(/*this*/ ж<VolumeDevice> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeDevice>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref VolumeHealthCondition @in, ж<VolumeHealthCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<VolumeHealthCondition> DeepCopy⁔(/*this*/ ж<VolumeHealthCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeHealthCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeHealthStatus> Ꮡin, ж<VolumeHealthStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HealthConditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHealthConditions, Ꮡout.ᏑHealthConditions);
        outΔ1.ValueSlot = new slice<VolumeHealthCondition>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<VolumeHealthStatus> DeepCopy⁔(/*this*/ ж<VolumeHealthStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeHealthStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeMount> Ꮡin, ж<VolumeMount> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RecursiveReadOnly != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRecursiveReadOnly, Ꮡout.ᏑRecursiveReadOnly);
        outΔ1.ValueSlot = @new<RecursiveReadOnlyMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MountPropagation != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMountPropagation, Ꮡout.ᏑMountPropagation);
        outΔ2.ValueSlot = @new<MountPropagationMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.BindMountOptions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBindMountOptions, Ꮡout.ᏑBindMountOptions);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<VolumeMount> DeepCopy⁔(/*this*/ ж<VolumeMount> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeMount>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeMountStatus> Ꮡin, ж<VolumeMountStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RecursiveReadOnly != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRecursiveReadOnly, Ꮡout.ᏑRecursiveReadOnly);
        outΔ1.ValueSlot = @new<RecursiveReadOnlyMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.VolumeStatus != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑVolumeStatus, Ꮡout.ᏑVolumeStatus);
        outΔ2.ValueSlot = @new<VolumeStatus>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<VolumeMountStatus> DeepCopy⁔(/*this*/ ж<VolumeMountStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeMountStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeNodeAffinity> Ꮡin, ж<VolumeNodeAffinity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Required != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRequired, Ꮡout.ᏑRequired);
        outΔ1.ValueSlot = @new<NodeSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<VolumeNodeAffinity> DeepCopy⁔(/*this*/ ж<VolumeNodeAffinity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeNodeAffinity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeProjection> Ꮡin, ж<VolumeProjection> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Secret != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSecret, Ꮡout.ᏑSecret);
        outΔ1.ValueSlot = @new<SecretProjection>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.DownwardAPI != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDownwardAPI, Ꮡout.ᏑDownwardAPI);
        outΔ2.ValueSlot = @new<DownwardAPIProjection>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.ConfigMap != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConfigMap, Ꮡout.ᏑConfigMap);
        outΔ3.ValueSlot = @new<ConfigMapProjection>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.ServiceAccountToken != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑServiceAccountToken, Ꮡout.ᏑServiceAccountToken);
        outΔ4.ValueSlot = @new<ServiceAccountTokenProjection>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.ClusterTrustBundle != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑClusterTrustBundle, Ꮡout.ᏑClusterTrustBundle);
        outΔ5.ValueSlot = @new<ClusterTrustBundleProjection>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.PodCertificate != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑPodCertificate, Ꮡout.ᏑPodCertificate);
        outΔ6.ValueSlot = @new<PodCertificateProjection>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    return;
}

internal static ж<VolumeProjection> DeepCopy⁔(/*this*/ ж<VolumeProjection> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeProjection>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeResourceRequirements> Ꮡin, ж<VolumeResourceRequirements> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Limits != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑLimits, Ꮡout.ᏑLimits);
        outΔ1.ValueSlot = new ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    if (@in.Requests != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRequests, Ꮡout.ᏑRequests);
        outΔ2.ValueSlot = new ResourceList(len(inΔ2.ValueSlot));
        foreach (var (key, val) in inΔ2.ValueSlot) {
            var evalᴛ2 = val.DeepCopy();
            (outΔ2.ValueSlot)[key] = evalᴛ2;
        }
    }
    return;
}

internal static ж<VolumeResourceRequirements> DeepCopy⁔(/*this*/ ж<VolumeResourceRequirements> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeResourceRequirements>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeSource> Ꮡin, ж<VolumeSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HostPath != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHostPath, Ꮡout.ᏑHostPath);
        outΔ1.ValueSlot = @new<HostPathVolumeSource>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.EmptyDir != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑEmptyDir, Ꮡout.ᏑEmptyDir);
        outΔ2.ValueSlot = @new<EmptyDirVolumeSource>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.GCEPersistentDisk != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑGCEPersistentDisk, Ꮡout.ᏑGCEPersistentDisk);
        outΔ3.ValueSlot = @new<GCEPersistentDiskVolumeSource>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.AWSElasticBlockStore != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAWSElasticBlockStore, Ꮡout.ᏑAWSElasticBlockStore);
        outΔ4.ValueSlot = @new<AWSElasticBlockStoreVolumeSource>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.GitRepo != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑGitRepo, Ꮡout.ᏑGitRepo);
        outΔ5.ValueSlot = @new<GitRepoVolumeSource>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.Secret != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑSecret, Ꮡout.ᏑSecret);
        outΔ6.ValueSlot = @new<SecretVolumeSource>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.NFS != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑNFS, Ꮡout.ᏑNFS);
        outΔ7.ValueSlot = @new<NFSVolumeSource>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.ISCSI != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑISCSI, Ꮡout.ᏑISCSI);
        outΔ8.ValueSlot = @new<ISCSIVolumeSource>();
        (inΔ8.ValueSlot).DeepCopyInto(outΔ8.ValueSlot);
    }
    if (@in.Glusterfs != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑGlusterfs, Ꮡout.ᏑGlusterfs);
        outΔ9.ValueSlot = @new<GlusterfsVolumeSource>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.PersistentVolumeClaim != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑPersistentVolumeClaim, Ꮡout.ᏑPersistentVolumeClaim);
        outΔ10.ValueSlot = @new<PersistentVolumeClaimVolumeSource>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    if (@in.RBD != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑRBD, Ꮡout.ᏑRBD);
        outΔ11.ValueSlot = @new<RBDVolumeSource>();
        (inΔ11.ValueSlot).DeepCopyInto(outΔ11.ValueSlot);
    }
    if (@in.FlexVolume != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑFlexVolume, Ꮡout.ᏑFlexVolume);
        outΔ12.ValueSlot = @new<FlexVolumeSource>();
        (inΔ12.ValueSlot).DeepCopyInto(outΔ12.ValueSlot);
    }
    if (@in.Cinder != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑCinder, Ꮡout.ᏑCinder);
        outΔ13.ValueSlot = @new<CinderVolumeSource>();
        (inΔ13.ValueSlot).DeepCopyInto(outΔ13.ValueSlot);
    }
    if (@in.CephFS != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑCephFS, Ꮡout.ᏑCephFS);
        outΔ14.ValueSlot = @new<CephFSVolumeSource>();
        (inΔ14.ValueSlot).DeepCopyInto(outΔ14.ValueSlot);
    }
    if (@in.Flocker != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑFlocker, Ꮡout.ᏑFlocker);
        outΔ15.ValueSlot = @new<FlockerVolumeSource>();
        (outΔ15.ValueSlot).Value = (inΔ15.ValueSlot).Value;
    }
    if (@in.DownwardAPI != nil) {
        var (inΔ16, outΔ16) = (Ꮡin.ᏑDownwardAPI, Ꮡout.ᏑDownwardAPI);
        outΔ16.ValueSlot = @new<DownwardAPIVolumeSource>();
        (inΔ16.ValueSlot).DeepCopyInto(outΔ16.ValueSlot);
    }
    if (@in.FC != nil) {
        var (inΔ17, outΔ17) = (Ꮡin.ᏑFC, Ꮡout.ᏑFC);
        outΔ17.ValueSlot = @new<FCVolumeSource>();
        (inΔ17.ValueSlot).DeepCopyInto(outΔ17.ValueSlot);
    }
    if (@in.AzureFile != nil) {
        var (inΔ18, outΔ18) = (Ꮡin.ᏑAzureFile, Ꮡout.ᏑAzureFile);
        outΔ18.ValueSlot = @new<AzureFileVolumeSource>();
        (outΔ18.ValueSlot).Value = (inΔ18.ValueSlot).Value;
    }
    if (@in.ConfigMap != nil) {
        var (inΔ19, outΔ19) = (Ꮡin.ᏑConfigMap, Ꮡout.ᏑConfigMap);
        outΔ19.ValueSlot = @new<ConfigMapVolumeSource>();
        (inΔ19.ValueSlot).DeepCopyInto(outΔ19.ValueSlot);
    }
    if (@in.VsphereVolume != nil) {
        var (inΔ20, outΔ20) = (Ꮡin.ᏑVsphereVolume, Ꮡout.ᏑVsphereVolume);
        outΔ20.ValueSlot = @new<VsphereVirtualDiskVolumeSource>();
        (outΔ20.ValueSlot).Value = (inΔ20.ValueSlot).Value;
    }
    if (@in.Quobyte != nil) {
        var (inΔ21, outΔ21) = (Ꮡin.ᏑQuobyte, Ꮡout.ᏑQuobyte);
        outΔ21.ValueSlot = @new<QuobyteVolumeSource>();
        (outΔ21.ValueSlot).Value = (inΔ21.ValueSlot).Value;
    }
    if (@in.AzureDisk != nil) {
        var (inΔ22, outΔ22) = (Ꮡin.ᏑAzureDisk, Ꮡout.ᏑAzureDisk);
        outΔ22.ValueSlot = @new<AzureDiskVolumeSource>();
        (inΔ22.ValueSlot).DeepCopyInto(outΔ22.ValueSlot);
    }
    if (@in.PhotonPersistentDisk != nil) {
        var (inΔ23, outΔ23) = (Ꮡin.ᏑPhotonPersistentDisk, Ꮡout.ᏑPhotonPersistentDisk);
        outΔ23.ValueSlot = @new<PhotonPersistentDiskVolumeSource>();
        (outΔ23.ValueSlot).Value = (inΔ23.ValueSlot).Value;
    }
    if (@in.Projected != nil) {
        var (inΔ24, outΔ24) = (Ꮡin.ᏑProjected, Ꮡout.ᏑProjected);
        outΔ24.ValueSlot = @new<ProjectedVolumeSource>();
        (inΔ24.ValueSlot).DeepCopyInto(outΔ24.ValueSlot);
    }
    if (@in.PortworxVolume != nil) {
        var (inΔ25, outΔ25) = (Ꮡin.ᏑPortworxVolume, Ꮡout.ᏑPortworxVolume);
        outΔ25.ValueSlot = @new<PortworxVolumeSource>();
        (outΔ25.ValueSlot).Value = (inΔ25.ValueSlot).Value;
    }
    if (@in.ScaleIO != nil) {
        var (inΔ26, outΔ26) = (Ꮡin.ᏑScaleIO, Ꮡout.ᏑScaleIO);
        outΔ26.ValueSlot = @new<ScaleIOVolumeSource>();
        (inΔ26.ValueSlot).DeepCopyInto(outΔ26.ValueSlot);
    }
    if (@in.StorageOS != nil) {
        var (inΔ27, outΔ27) = (Ꮡin.ᏑStorageOS, Ꮡout.ᏑStorageOS);
        outΔ27.ValueSlot = @new<StorageOSVolumeSource>();
        (inΔ27.ValueSlot).DeepCopyInto(outΔ27.ValueSlot);
    }
    if (@in.CSI != nil) {
        var (inΔ28, outΔ28) = (Ꮡin.ᏑCSI, Ꮡout.ᏑCSI);
        outΔ28.ValueSlot = @new<CSIVolumeSource>();
        (inΔ28.ValueSlot).DeepCopyInto(outΔ28.ValueSlot);
    }
    if (@in.Ephemeral != nil) {
        var (inΔ29, outΔ29) = (Ꮡin.ᏑEphemeral, Ꮡout.ᏑEphemeral);
        outΔ29.ValueSlot = @new<EphemeralVolumeSource>();
        (inΔ29.ValueSlot).DeepCopyInto(outΔ29.ValueSlot);
    }
    if (@in.Image != nil) {
        var (inΔ30, outΔ30) = (Ꮡin.ᏑImage, Ꮡout.ᏑImage);
        outΔ30.ValueSlot = @new<ImageVolumeSource>();
        (outΔ30.ValueSlot).Value = (inΔ30.ValueSlot).Value;
    }
    return;
}

internal static ж<VolumeSource> DeepCopy⁔(/*this*/ ж<VolumeSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeStatus> Ꮡin, ж<VolumeStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Image != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑImage, Ꮡout.ᏑImage);
        outΔ1.ValueSlot = @new<ImageVolumeStatus>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<VolumeStatus> DeepCopy⁔(/*this*/ ж<VolumeStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref VsphereVirtualDiskVolumeSource @in, ж<VsphereVirtualDiskVolumeSource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<VsphereVirtualDiskVolumeSource> DeepCopy⁔(/*this*/ ж<VsphereVirtualDiskVolumeSource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VsphereVirtualDiskVolumeSource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WeightedPodAffinityTerm> Ꮡin, ж<WeightedPodAffinityTerm> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPodAffinityTerm.DeepCopyInto(Ꮡout.ᏑPodAffinityTerm);
    return;
}

internal static ж<WeightedPodAffinityTerm> DeepCopy⁔(/*this*/ ж<WeightedPodAffinityTerm> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WeightedPodAffinityTerm>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WindowsSecurityContextOptions> Ꮡin, ж<WindowsSecurityContextOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.GMSACredentialSpecName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑGMSACredentialSpecName, Ꮡout.ᏑGMSACredentialSpecName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.GMSACredentialSpec != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGMSACredentialSpec, Ꮡout.ᏑGMSACredentialSpec);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.RunAsUserName != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑRunAsUserName, Ꮡout.ᏑRunAsUserName);
        outΔ3.ValueSlot = @new<@string>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.HostProcess != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑHostProcess, Ꮡout.ᏑHostProcess);
        outΔ4.ValueSlot = @new<bool>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<WindowsSecurityContextOptions> DeepCopy⁔(/*this*/ ж<WindowsSecurityContextOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WindowsSecurityContextOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
