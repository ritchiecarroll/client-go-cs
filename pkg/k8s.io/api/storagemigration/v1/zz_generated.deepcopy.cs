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

namespace go.k8s.io.api.storagemigration;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersionMigration> Ꮡin, ж<StorageVersionMigration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<StorageVersionMigration> DeepCopy⁔(/*this*/ ж<StorageVersionMigration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionMigration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageVersionMigration> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageVersionMigrationжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersionMigrationList> Ꮡin, ж<StorageVersionMigrationList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<StorageVersionMigration>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageVersionMigrationList> DeepCopy⁔(/*this*/ ж<StorageVersionMigrationList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionMigrationList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StorageVersionMigrationList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StorageVersionMigrationListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StorageVersionMigrationSpec @in, ж<StorageVersionMigrationSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Resource = @in.Resource;
    return;
}

internal static ж<StorageVersionMigrationSpec> DeepCopy⁔(/*this*/ ж<StorageVersionMigrationSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionMigrationSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StorageVersionMigrationStatus> Ꮡin, ж<StorageVersionMigrationStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<metav1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StorageVersionMigrationStatus> DeepCopy⁔(/*this*/ ж<StorageVersionMigrationStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StorageVersionMigrationStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
