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

partial class v1alpha1_package {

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

} // end v1alpha1_package
