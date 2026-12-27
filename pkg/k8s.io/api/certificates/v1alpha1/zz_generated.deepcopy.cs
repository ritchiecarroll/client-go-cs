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

namespace go.k8s.io.api.certificates;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin, ж<ClusterTrustBundle> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    return;
}

internal static ж<ClusterTrustBundle> DeepCopy⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundle>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterTrustBundle> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterTrustBundleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin, ж<ClusterTrustBundleList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ClusterTrustBundle>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ClusterTrustBundleList> DeepCopy⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundleList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterTrustBundleList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterTrustBundleListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ClusterTrustBundleSpec @in, ж<ClusterTrustBundleSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ClusterTrustBundleSpec> DeepCopy⁔(/*this*/ ж<ClusterTrustBundleSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterTrustBundleSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha1_package
