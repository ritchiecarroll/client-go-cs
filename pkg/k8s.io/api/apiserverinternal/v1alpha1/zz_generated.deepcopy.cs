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

namespace go.k8s.io.api.apiserverinternal;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ServerStorageVersion> Ꮡin, ж<ServerStorageVersion> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.DecodableVersions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDecodableVersions, Ꮡout.ᏑDecodableVersions);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ServedVersions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑServedVersions, Ꮡout.ᏑServedVersions);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<ServerStorageVersion> DeepCopy⁔(/*this*/ ж<ServerStorageVersion> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServerStorageVersion>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersion> Ꮡin, ж<StorageVersion> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<StorageVersion> DeepCopy⁔(/*this*/ ж<StorageVersion> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersion>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageVersion> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageVersionжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StorageVersionCondition @in, ж<StorageVersionCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<StorageVersionCondition> DeepCopy⁔(/*this*/ ж<StorageVersionCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersionList> Ꮡin, ж<StorageVersionList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<StorageVersion>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageVersionList> DeepCopy⁔(/*this*/ ж<StorageVersionList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageVersionList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageVersionListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StorageVersionSpec @in, ж<StorageVersionSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<StorageVersionSpec> DeepCopy⁔(/*this*/ ж<StorageVersionSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersionStatus> Ꮡin, ж<StorageVersionStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.StorageVersions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStorageVersions, Ꮡout.ᏑStorageVersions);
        outΔ1.ValueSlot = new slice<ServerStorageVersion>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.CommonEncodingVersion != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCommonEncodingVersion, Ꮡout.ᏑCommonEncodingVersion);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ3.ValueSlot = new slice<StorageVersionCondition>(len(inΔ3.ValueSlot), () => new());
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            (inΔ3.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageVersionStatus> DeepCopy⁔(/*this*/ ж<StorageVersionStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package
