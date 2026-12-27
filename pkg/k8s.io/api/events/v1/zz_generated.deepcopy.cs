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

namespace go.k8s.io.api.events;

using corev1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Event> Ꮡin, ж<Event> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @in.EventTime.DeepCopyInto(Ꮡout.ᏑEventTime);
    if (@in.Series != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSeries, Ꮡout.ᏑSeries);
        outΔ1.ValueSlot = @new<EventSeries>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    @out.Regarding = @in.Regarding;
    if (@in.Related != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRelated, Ꮡout.ᏑRelated);
        outΔ2.ValueSlot = @new<corev1.ObjectReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    @out.DeprecatedSource = @in.DeprecatedSource;
    @in.DeprecatedFirstTimestamp.DeepCopyInto(Ꮡout.ᏑDeprecatedFirstTimestamp);
    @in.DeprecatedLastTimestamp.DeepCopyInto(Ꮡout.ᏑDeprecatedLastTimestamp);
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

} // end v1_package
