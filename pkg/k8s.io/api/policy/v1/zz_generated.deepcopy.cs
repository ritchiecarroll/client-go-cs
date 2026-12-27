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

namespace go.k8s.io.api.policy;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Eviction> Ꮡin, ж<Eviction> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.DeleteOptions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDeleteOptions, Ꮡout.ᏑDeleteOptions);
        outΔ1.ValueSlot = @new<metav1.DeleteOptions>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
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

internal static void DeepCopyInto⁔(/*this*/ ж<PodDisruptionBudget> Ꮡin, ж<PodDisruptionBudget> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PodDisruptionBudget> DeepCopy⁔(/*this*/ ж<PodDisruptionBudget> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDisruptionBudget>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodDisruptionBudget> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodDisruptionBudgetжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodDisruptionBudgetList> Ꮡin, ж<PodDisruptionBudgetList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PodDisruptionBudget>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodDisruptionBudgetList> DeepCopy⁔(/*this*/ ж<PodDisruptionBudgetList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDisruptionBudgetList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodDisruptionBudgetList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodDisruptionBudgetListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodDisruptionBudgetSpec> Ꮡin, ж<PodDisruptionBudgetSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MinAvailable != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMinAvailable, Ꮡout.ᏑMinAvailable);
        outΔ1.ValueSlot = @new<intstr.IntOrString>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.MaxUnavailable != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑMaxUnavailable, Ꮡout.ᏑMaxUnavailable);
        outΔ3.ValueSlot = @new<intstr.IntOrString>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.UnhealthyPodEvictionPolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑUnhealthyPodEvictionPolicy, Ꮡout.ᏑUnhealthyPodEvictionPolicy);
        outΔ4.ValueSlot = @new<UnhealthyPodEvictionPolicyType>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<PodDisruptionBudgetSpec> DeepCopy⁔(/*this*/ ж<PodDisruptionBudgetSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDisruptionBudgetSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodDisruptionBudgetStatus> Ꮡin, ж<PodDisruptionBudgetStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.DisruptedPods != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDisruptedPods, Ꮡout.ᏑDisruptedPods);
        outΔ1.ValueSlot = new map<@string, metav1.Time>(len(inΔ1.ValueSlot));
        foreach (var (key, vᴛ1) in inΔ1.ValueSlot) {
            ref var val = ref heap(new metav1.Time(), out var Ꮡval);
            val = vᴛ1;

            var evalᴛ1 = Ꮡval.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1.Value;
        }
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<metav1.Condition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodDisruptionBudgetStatus> DeepCopy⁔(/*this*/ ж<PodDisruptionBudgetStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodDisruptionBudgetStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
