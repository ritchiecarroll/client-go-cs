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

using v1 = global::go.k8s.io.api.coordination.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<Lease> Ꮡin, ж<Lease> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<Lease> DeepCopy⁔(/*this*/ ж<Lease> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Lease>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Lease> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LeaseжObject(c);
    }
    return default;
}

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

internal static void DeepCopyInto⁔(/*this*/ ж<LeaseList> Ꮡin, ж<LeaseList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Lease>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LeaseList> DeepCopy⁔(/*this*/ ж<LeaseList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LeaseList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<LeaseList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new LeaseListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LeaseSpec> Ꮡin, ж<LeaseSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HolderIdentity != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHolderIdentity, Ꮡout.ᏑHolderIdentity);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.LeaseDurationSeconds != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLeaseDurationSeconds, Ꮡout.ᏑLeaseDurationSeconds);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.AcquireTime != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAcquireTime, Ꮡout.ᏑAcquireTime);
        outΔ3.ValueSlot = (inΔ3.ValueSlot).DeepCopy();
    }
    if (@in.RenewTime != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRenewTime, Ꮡout.ᏑRenewTime);
        outΔ4.ValueSlot = (inΔ4.ValueSlot).DeepCopy();
    }
    if (@in.LeaseTransitions != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑLeaseTransitions, Ꮡout.ᏑLeaseTransitions);
        outΔ5.ValueSlot = @new<int32>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.Strategy != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑStrategy, Ꮡout.ᏑStrategy);
        outΔ6.ValueSlot = @new<v1.CoordinatedLeaseStrategy>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.PreferredHolder != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑPreferredHolder, Ꮡout.ᏑPreferredHolder);
        outΔ7.ValueSlot = @new<@string>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<LeaseSpec> DeepCopy⁔(/*this*/ ж<LeaseSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LeaseSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1beta1_package
