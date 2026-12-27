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

namespace go.k8s.io.api.lifecycle;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Eviction> Ꮡin, ж<Eviction> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Eviction> DeepCopy⁔(/*this*/ ж<Eviction> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Eviction>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Eviction> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EvictionжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionList> Ꮡin, ж<EvictionList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Eviction>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EvictionList> DeepCopy⁔(/*this*/ ж<EvictionList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EvictionList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EvictionListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref EvictionPodReference @in, ж<EvictionPodReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<EvictionPodReference> DeepCopy⁔(/*this*/ ж<EvictionPodReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionPodReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionRequest> Ꮡin, ж<EvictionRequest> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<EvictionRequest> DeepCopy⁔(/*this*/ ж<EvictionRequest> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequest>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EvictionRequest> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EvictionRequestжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionRequestList> Ꮡin, ж<EvictionRequestList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<EvictionRequest>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EvictionRequestList> DeepCopy⁔(/*this*/ ж<EvictionRequestList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequestList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<EvictionRequestList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new EvictionRequestListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref EvictionRequestPodReference @in, ж<EvictionRequestPodReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<EvictionRequestPodReference> DeepCopy⁔(/*this*/ ж<EvictionRequestPodReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequestPodReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionRequestSpec> Ꮡin, ж<EvictionRequestSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<EvictionRequestSpec> DeepCopy⁔(/*this*/ ж<EvictionRequestSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequestSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionRequestStatus> Ꮡin, ж<EvictionRequestStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<v1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.ObservedGeneration != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑObservedGeneration, Ꮡout.ᏑObservedGeneration);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<EvictionRequestStatus> DeepCopy⁔(/*this*/ ж<EvictionRequestStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequestStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionRequestTarget> Ꮡin, ж<EvictionRequestTarget> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Pod != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPod, Ꮡout.ᏑPod);
        outΔ1.ValueSlot = @new<EvictionRequestPodReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<EvictionRequestTarget> DeepCopy⁔(/*this*/ ж<EvictionRequestTarget> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionRequestTarget>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionSpec> Ꮡin, ж<EvictionSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<EvictionSpec> DeepCopy⁔(/*this*/ ж<EvictionSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionStatus> Ꮡin, ж<EvictionStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<v1.Condition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.ObservedGeneration != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑObservedGeneration, Ꮡout.ᏑObservedGeneration);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Requesters != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑRequesters, Ꮡout.ᏑRequesters);
        outΔ3.ValueSlot = new slice<Requester>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.TargetResponders != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑTargetResponders, Ꮡout.ᏑTargetResponders);
        outΔ4.ValueSlot = new slice<TargetResponder>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.Responders != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑResponders, Ꮡout.ᏑResponders);
        outΔ5.ValueSlot = new slice<ResponderStatus>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    return;
}

internal static ж<EvictionStatus> DeepCopy⁔(/*this*/ ж<EvictionStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<EvictionTarget> Ꮡin, ж<EvictionTarget> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Pod != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPod, Ꮡout.ᏑPod);
        outΔ1.ValueSlot = @new<EvictionPodReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<EvictionTarget> DeepCopy⁔(/*this*/ ж<EvictionTarget> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<EvictionTarget>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Requester @in, ж<Requester> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Requester> DeepCopy⁔(/*this*/ ж<Requester> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Requester>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResponderStatus> Ꮡin, ж<ResponderStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.StartTime != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStartTime, Ꮡout.ᏑStartTime);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    if (@in.HeartbeatTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑHeartbeatTime, Ꮡout.ᏑHeartbeatTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.ExpectedCompletionTime != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑExpectedCompletionTime, Ꮡout.ᏑExpectedCompletionTime);
        outΔ3.ValueSlot = (inΔ3.ValueSlot).DeepCopy();
    }
    if (@in.CompletionTime != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑCompletionTime, Ꮡout.ᏑCompletionTime);
        outΔ4.ValueSlot = (inΔ4.ValueSlot).DeepCopy();
    }
    if (@in.Message != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑMessage, Ꮡout.ᏑMessage);
        outΔ5.ValueSlot = @new<@string>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<ResponderStatus> DeepCopy⁔(/*this*/ ж<ResponderStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResponderStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TargetResponder> Ꮡin, ж<TargetResponder> Ꮡout) {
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

internal static ж<TargetResponder> DeepCopy⁔(/*this*/ ж<TargetResponder> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TargetResponder>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package
