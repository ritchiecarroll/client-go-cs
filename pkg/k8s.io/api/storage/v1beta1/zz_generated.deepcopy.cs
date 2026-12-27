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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1beta1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<CSIDriver> Ꮡin, ж<CSIDriver> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<CSIDriver> DeepCopy⁔(/*this*/ ж<CSIDriver> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIDriver>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSIDriver> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSIDriverжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIDriverList> Ꮡin, ж<CSIDriverList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CSIDriver>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CSIDriverList> DeepCopy⁔(/*this*/ ж<CSIDriverList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIDriverList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSIDriverList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSIDriverListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIDriverSpec> Ꮡin, ж<CSIDriverSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AttachRequired != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAttachRequired, Ꮡout.ᏑAttachRequired);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.PodInfoOnMount != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPodInfoOnMount, Ꮡout.ᏑPodInfoOnMount);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.VolumeLifecycleModes != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑVolumeLifecycleModes, Ꮡout.ᏑVolumeLifecycleModes);
        outΔ3.ValueSlot = new slice<VolumeLifecycleMode>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.StorageCapacity != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑStorageCapacity, Ꮡout.ᏑStorageCapacity);
        outΔ4.ValueSlot = @new<bool>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.FSGroupPolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑFSGroupPolicy, Ꮡout.ᏑFSGroupPolicy);
        outΔ5.ValueSlot = @new<FSGroupPolicy>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.TokenRequests != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑTokenRequests, Ꮡout.ᏑTokenRequests);
        outΔ6.ValueSlot = new slice<TokenRequest>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    if (@in.RequiresRepublish != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑRequiresRepublish, Ꮡout.ᏑRequiresRepublish);
        outΔ7.ValueSlot = @new<bool>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.SELinuxMount != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑSELinuxMount, Ꮡout.ᏑSELinuxMount);
        outΔ8.ValueSlot = @new<bool>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.NodeAllocatableUpdatePeriodSeconds != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑNodeAllocatableUpdatePeriodSeconds, Ꮡout.ᏑNodeAllocatableUpdatePeriodSeconds);
        outΔ9.ValueSlot = @new<int64>();
        (outΔ9.ValueSlot).Value = (inΔ9.ValueSlot).Value;
    }
    if (@in.ServiceAccountTokenInSecrets != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑServiceAccountTokenInSecrets, Ꮡout.ᏑServiceAccountTokenInSecrets);
        outΔ10.ValueSlot = @new<bool>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    if (@in.PreventPodSchedulingIfMissing != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑPreventPodSchedulingIfMissing, Ꮡout.ᏑPreventPodSchedulingIfMissing);
        outΔ11.ValueSlot = @new<bool>();
        (outΔ11.ValueSlot).Value = (inΔ11.ValueSlot).Value;
    }
    return;
}

internal static ж<CSIDriverSpec> DeepCopy⁔(/*this*/ ж<CSIDriverSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIDriverSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSINode> Ꮡin, ж<CSINode> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<CSINode> DeepCopy⁔(/*this*/ ж<CSINode> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSINode>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSINode> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSINodeжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSINodeDriver> Ꮡin, ж<CSINodeDriver> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TopologyKeys != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTopologyKeys, Ꮡout.ᏑTopologyKeys);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Allocatable != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAllocatable, Ꮡout.ᏑAllocatable);
        outΔ2.ValueSlot = @new<VolumeNodeResources>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<CSINodeDriver> DeepCopy⁔(/*this*/ ж<CSINodeDriver> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSINodeDriver>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSINodeList> Ꮡin, ж<CSINodeList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CSINode>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CSINodeList> DeepCopy⁔(/*this*/ ж<CSINodeList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSINodeList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSINodeList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSINodeListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSINodeSpec> Ꮡin, ж<CSINodeSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Drivers != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDrivers, Ꮡout.ᏑDrivers);
        outΔ1.ValueSlot = new slice<CSINodeDriver>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CSINodeSpec> DeepCopy⁔(/*this*/ ж<CSINodeSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSINodeSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSINodeStatus> Ꮡin, ж<CSINodeStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.StorageHealth != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStorageHealth, Ꮡout.ᏑStorageHealth);
        outΔ1.ValueSlot = new slice<StorageHealth>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CSINodeStatus> DeepCopy⁔(/*this*/ ж<CSINodeStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSINodeStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIStorageCapacity> Ꮡin, ж<CSIStorageCapacity> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.NodeTopology != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeTopology, Ꮡout.ᏑNodeTopology);
        outΔ1.ValueSlot = @new<v1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Capacity != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCapacity, Ꮡout.ᏑCapacity);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.MaximumVolumeSize != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMaximumVolumeSize, Ꮡout.ᏑMaximumVolumeSize);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ3.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ3.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<CSIStorageCapacity> DeepCopy⁔(/*this*/ ж<CSIStorageCapacity> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIStorageCapacity>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSIStorageCapacity> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSIStorageCapacityжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡin, ж<CSIStorageCapacityList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CSIStorageCapacity>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CSIStorageCapacityList> DeepCopy⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CSIStorageCapacityList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CSIStorageCapacityList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CSIStorageCapacityListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageClass> Ꮡin, ж<StorageClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Parameters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParameters, Ꮡout.ᏑParameters);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.ReclaimPolicy != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑReclaimPolicy, Ꮡout.ᏑReclaimPolicy);
        outΔ2.ValueSlot = @new<corev1.PersistentVolumeReclaimPolicy>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.MountOptions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMountOptions, Ꮡout.ᏑMountOptions);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.AllowVolumeExpansion != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAllowVolumeExpansion, Ꮡout.ᏑAllowVolumeExpansion);
        outΔ4.ValueSlot = @new<bool>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.VolumeBindingMode != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑVolumeBindingMode, Ꮡout.ᏑVolumeBindingMode);
        outΔ5.ValueSlot = @new<VolumeBindingMode>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.AllowedTopologies != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑAllowedTopologies, Ꮡout.ᏑAllowedTopologies);
        outΔ6.ValueSlot = new slice<corev1.TopologySelectorTerm>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageClass> DeepCopy⁔(/*this*/ ж<StorageClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageClassList> Ꮡin, ж<StorageClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<StorageClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageClassList> DeepCopy⁔(/*this*/ ж<StorageClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageClassListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageHealth> Ꮡin, ж<StorageHealth> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HealthConditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHealthConditions, Ꮡout.ᏑHealthConditions);
        outΔ1.ValueSlot = new slice<StorageHealthCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageHealth> DeepCopy⁔(/*this*/ ж<StorageHealth> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageHealth>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageHealthCondition> Ꮡin, ж<StorageHealthCondition> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AccessMode != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAccessMode, Ꮡout.ᏑAccessMode);
        outΔ1.ValueSlot = @new<corev1.PersistentVolumeAccessMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.VolumeMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑVolumeMode, Ꮡout.ᏑVolumeMode);
        outΔ2.ValueSlot = @new<corev1.PersistentVolumeMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<StorageHealthCondition> DeepCopy⁔(/*this*/ ж<StorageHealthCondition> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageHealthCondition>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TokenRequest> Ꮡin, ж<TokenRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ExpirationSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExpirationSeconds, Ꮡout.ᏑExpirationSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<TokenRequest> DeepCopy⁔(/*this*/ ж<TokenRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TokenRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttachment> Ꮡin, ж<VolumeAttachment> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<VolumeAttachment> DeepCopy⁔(/*this*/ ж<VolumeAttachment> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttachment>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<VolumeAttachment> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new VolumeAttachmentжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttachmentList> Ꮡin, ж<VolumeAttachmentList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<VolumeAttachment>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<VolumeAttachmentList> DeepCopy⁔(/*this*/ ж<VolumeAttachmentList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttachmentList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<VolumeAttachmentList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new VolumeAttachmentListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡin, ж<VolumeAttachmentSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PersistentVolumeName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPersistentVolumeName, Ꮡout.ᏑPersistentVolumeName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.InlineVolumeSpec != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑInlineVolumeSpec, Ꮡout.ᏑInlineVolumeSpec);
        outΔ2.ValueSlot = @new<corev1.PersistentVolumeSpec>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<VolumeAttachmentSource> DeepCopy⁔(/*this*/ ж<VolumeAttachmentSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttachmentSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡin, ж<VolumeAttachmentSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑSource.DeepCopyInto(Ꮡout.ᏑSource);
    return;
}

internal static ж<VolumeAttachmentSpec> DeepCopy⁔(/*this*/ ж<VolumeAttachmentSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttachmentSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡin, ж<VolumeAttachmentStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.AttachmentMetadata != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAttachmentMetadata, Ꮡout.ᏑAttachmentMetadata);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.AttachError != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAttachError, Ꮡout.ᏑAttachError);
        outΔ2.ValueSlot = @new<VolumeError>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.DetachError != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDetachError, Ꮡout.ᏑDetachError);
        outΔ3.ValueSlot = @new<VolumeError>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<VolumeAttachmentStatus> DeepCopy⁔(/*this*/ ж<VolumeAttachmentStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttachmentStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttributesClass> Ꮡin, ж<VolumeAttributesClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Parameters != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParameters, Ꮡout.ᏑParameters);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<VolumeAttributesClass> DeepCopy⁔(/*this*/ ж<VolumeAttributesClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttributesClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<VolumeAttributesClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new VolumeAttributesClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡin, ж<VolumeAttributesClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<VolumeAttributesClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<VolumeAttributesClassList> DeepCopy⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeAttributesClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<VolumeAttributesClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new VolumeAttributesClassListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeError> Ꮡin, ж<VolumeError> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.Time.DeepCopyInto(Ꮡout.ᏑTime);
    if (@in.ErrorCode != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑErrorCode, Ꮡout.ᏑErrorCode);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<VolumeError> DeepCopy⁔(/*this*/ ж<VolumeError> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeError>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<VolumeNodeResources> Ꮡin, ж<VolumeNodeResources> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Count != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCount, Ꮡout.ᏑCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<VolumeNodeResources> DeepCopy⁔(/*this*/ ж<VolumeNodeResources> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<VolumeNodeResources>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1beta1_package
