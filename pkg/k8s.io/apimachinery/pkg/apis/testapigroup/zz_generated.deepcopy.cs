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

namespace go.k8s.io.apimachinery.pkg.apis;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class testapigroup_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Carp> Ꮡin, ж<Carp> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Carp> DeepCopy⁔(/*this*/ ж<Carp> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Carp>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Carp> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CarpжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref CarpCondition @in, ж<CarpCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastProbeTime.DeepCopyInto(Ꮡout.ᏑLastProbeTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<CarpCondition> DeepCopy⁔(/*this*/ ж<CarpCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CarpCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CarpInfo> Ꮡin, ж<CarpInfo> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.C != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑC, Ꮡout.ᏑC);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<CarpInfo> DeepCopy⁔(/*this*/ ж<CarpInfo> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CarpInfo>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CarpList> Ꮡin, ж<CarpList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Carp>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CarpList> DeepCopy⁔(/*this*/ ж<CarpList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CarpList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CarpList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CarpListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CarpSpec> Ꮡin, ж<CarpSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TerminationGracePeriodSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTerminationGracePeriodSeconds, Ꮡout.ᏑTerminationGracePeriodSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ActiveDeadlineSeconds != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑActiveDeadlineSeconds, Ꮡout.ᏑActiveDeadlineSeconds);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.NodeSelector != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ3.ValueSlot = new map<@string, @string>(len(inΔ3.ValueSlot));
        foreach (var (key, val) in inΔ3.ValueSlot) {
            (outΔ3.ValueSlot)[key] = val;
        }
    }
    return;
}

internal static ж<CarpSpec> DeepCopy⁔(/*this*/ ж<CarpSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CarpSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CarpStatus> Ꮡin, ж<CarpStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<CarpCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.StartTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑStartTime, Ꮡout.ᏑStartTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.Infos != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑInfos, Ꮡout.ᏑInfos);
        outΔ3.ValueSlot = new slice<CarpInfo>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CarpStatus> DeepCopy⁔(/*this*/ ж<CarpStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CarpStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end testapigroup_package
