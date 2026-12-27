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

namespace go.k8s.io.api.node;

using v1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Overhead> Ꮡin, ж<Overhead> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodFixed != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodFixed, Ꮡout.ᏑPodFixed);
        outΔ1.ValueSlot = new v1.ResourceList(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            var evalᴛ1 = val.DeepCopy();
            (outΔ1.ValueSlot)[key] = evalᴛ1;
        }
    }
    return;
}

internal static ж<Overhead> DeepCopy⁔(/*this*/ ж<Overhead> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Overhead>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RuntimeClass> Ꮡin, ж<RuntimeClass> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<RuntimeClass> DeepCopy⁔(/*this*/ ж<RuntimeClass> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RuntimeClass>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RuntimeClass> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RuntimeClassжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RuntimeClassList> Ꮡin, ж<RuntimeClassList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<RuntimeClass>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<RuntimeClassList> DeepCopy⁔(/*this*/ ж<RuntimeClassList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RuntimeClassList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RuntimeClassList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RuntimeClassListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RuntimeClassSpec> Ꮡin, ж<RuntimeClassSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Overhead != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOverhead, Ꮡout.ᏑOverhead);
        outΔ1.ValueSlot = @new<Overhead>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Scheduling != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑScheduling, Ꮡout.ᏑScheduling);
        outΔ2.ValueSlot = @new<Scheduling>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<RuntimeClassSpec> DeepCopy⁔(/*this*/ ж<RuntimeClassSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RuntimeClassSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Scheduling> Ꮡin, ж<Scheduling> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.NodeSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑNodeSelector, Ꮡout.ᏑNodeSelector);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.Tolerations != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTolerations, Ꮡout.ᏑTolerations);
        outΔ2.ValueSlot = new slice<v1.Toleration>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Scheduling> DeepCopy⁔(/*this*/ ж<Scheduling> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Scheduling>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package
