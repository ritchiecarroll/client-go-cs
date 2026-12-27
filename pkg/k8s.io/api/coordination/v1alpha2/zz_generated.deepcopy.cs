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

namespace go.k8s.io.api.coordination;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha2_package {

internal static void DeepCopyInto⁔(/*this*/ ж<LeaseCandidate> Ꮡin, ж<LeaseCandidate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<LeaseCandidate> DeepCopy⁔(/*this*/ ж<LeaseCandidate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LeaseCandidate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LeaseCandidate> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LeaseCandidateжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LeaseCandidateList> Ꮡin, ж<LeaseCandidateList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<LeaseCandidate>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LeaseCandidateList> DeepCopy⁔(/*this*/ ж<LeaseCandidateList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LeaseCandidateList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LeaseCandidateList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LeaseCandidateListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡin, ж<LeaseCandidateSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PingTime != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPingTime, Ꮡout.ᏑPingTime);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    if (@in.RenewTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRenewTime, Ꮡout.ᏑRenewTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<LeaseCandidateSpec> DeepCopy⁔(/*this*/ ж<LeaseCandidateSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LeaseCandidateSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha2_package
