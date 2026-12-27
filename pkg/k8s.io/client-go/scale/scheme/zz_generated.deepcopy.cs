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

namespace go.k8s.io.client_go.scale;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class scheme_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Scale> Ꮡin, ж<Scale> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Scale> DeepCopy⁔(/*this*/ ж<Scale> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Scale>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Scale> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ScaleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ScaleSpec @in, ж<ScaleSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ScaleSpec> DeepCopy⁔(/*this*/ ж<ScaleSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ScaleStatus> Ꮡin, ж<ScaleStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<v1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<ScaleStatus> DeepCopy⁔(/*this*/ ж<ScaleStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end scheme_package
