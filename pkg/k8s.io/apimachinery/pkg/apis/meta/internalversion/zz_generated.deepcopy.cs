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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using fields = global::go.k8s.io.apimachinery.pkg.fields_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using labels = global::go.k8s.io.apimachinery.pkg.labels_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class internalversion_package {

internal static void DeepCopyInto⁔(/*this*/ ж<List> Ꮡin, ж<List> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.Object>(len(inΔ1.ValueSlot));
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

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<List> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListжObject(c);
    }
    return default;
}

internal static partial void DeepCopyInto⁔(/*this*/ ж<ListOptions> Ꮡin, ж<ListOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.LabelSelector != nil) {
        @out.LabelSelector = @in.LabelSelector.DeepCopySelector();
    }
    if (@in.FieldSelector != nil) {
        @out.FieldSelector = @in.FieldSelector.DeepCopySelector();
    }
    if (@in.TimeoutSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeoutSeconds, Ꮡout.ᏑTimeoutSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SendInitialEvents != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSendInitialEvents, Ꮡout.ᏑSendInitialEvents);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ListOptions> DeepCopy⁔(/*this*/ ж<ListOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ListOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ListOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListOptionsжObject(c);
    }
    return default;
}

} // end internalversion_package
