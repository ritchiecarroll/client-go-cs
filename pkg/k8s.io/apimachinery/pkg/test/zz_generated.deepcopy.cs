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

namespace go.k8s.io.apimachinery.pkg;

using Δruntime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class test_package {

internal static void DeepCopyInto⁔(/*this*/ ж<List> Ꮡin, ж<List> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Δruntime.Object>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            if ((inΔ1.ValueSlot)[i] != nil) {
                var evalᴛ1 = (inΔ1.ValueSlot)[i].DeepCopyObject();
                (outΔ1.ValueSlot)[i] = evalᴛ1;
            }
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

internal static Δruntime.Object DeepCopyObject⁔(/*this*/ ж<List> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ListV1> Ꮡin, ж<ListV1> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Δruntime.RawExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ListV1> DeepCopy⁔(/*this*/ ж<ListV1> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ListV1>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static Δruntime.Object DeepCopyObject⁔(/*this*/ ж<ListV1> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListV1жObject(c);
    }
    return default;
}

} // end test_package
