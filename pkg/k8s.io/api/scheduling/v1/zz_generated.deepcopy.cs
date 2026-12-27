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

namespace go.k8s.io.api.scheduling;

using corev1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityClass> Ꮡin, ж<PriorityClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.PreemptionPolicy != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ1.ValueSlot = @new<corev1.PreemptionPolicy>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PriorityClass> DeepCopy⁔(/*this*/ ж<PriorityClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PriorityClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PriorityClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PriorityClassList> Ꮡin, ж<PriorityClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PriorityClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PriorityClassList> DeepCopy⁔(/*this*/ ж<PriorityClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PriorityClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PriorityClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PriorityClassListжObject(c);
    }
    return default;
}

} // end v1_package
