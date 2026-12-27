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

namespace go.k8s.io.api.scheduling;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1alpha3_package {

internal static void DeepCopyInto⁔(/*this*/ ref AllCompositeDisruptionMode @in, ж<AllCompositeDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AllCompositeDisruptionMode> DeepCopy⁔(/*this*/ ж<AllCompositeDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AllCompositeDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref AllDisruptionMode @in, ж<AllDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<AllDisruptionMode> DeepCopy⁔(/*this*/ ж<AllDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AllDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref BasicSchedulingPolicy @in, ж<BasicSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<BasicSchedulingPolicy> DeepCopy⁔(/*this*/ ж<BasicSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<BasicSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref CompositeBasicSchedulingPolicy @in, ж<CompositeBasicSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<CompositeBasicSchedulingPolicy> DeepCopy⁔(/*this*/ ж<CompositeBasicSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositeBasicSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositeDisruptionMode> Ꮡin, ж<CompositeDisruptionMode> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Single != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSingle, Ꮡout.ᏑSingle);
        outΔ1.ValueSlot = @new<SingleCompositeDisruptionMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.All != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAll, Ꮡout.ᏑAll);
        outΔ2.ValueSlot = @new<AllCompositeDisruptionMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<CompositeDisruptionMode> DeepCopy⁔(/*this*/ ж<CompositeDisruptionMode> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositeDisruptionMode>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref CompositeGangSchedulingPolicy @in, ж<CompositeGangSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<CompositeGangSchedulingPolicy> DeepCopy⁔(/*this*/ ж<CompositeGangSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositeGangSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroup> Ꮡin, ж<CompositePodGroup> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<CompositePodGroup> DeepCopy⁔(/*this*/ ж<CompositePodGroup> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroup>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CompositePodGroup> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CompositePodGroupжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupList> Ꮡin, ж<CompositePodGroupList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CompositePodGroup>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CompositePodGroupList> DeepCopy⁔(/*this*/ ж<CompositePodGroupList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CompositePodGroupList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CompositePodGroupListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupSchedulingConstraints> Ꮡin, ж<CompositePodGroupSchedulingConstraints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Topology != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTopology, Ꮡout.ᏑTopology);
        outΔ1.ValueSlot = new slice<TopologyConstraint>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<CompositePodGroupSchedulingConstraints> DeepCopy⁔(/*this*/ ж<CompositePodGroupSchedulingConstraints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupSchedulingConstraints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupSchedulingPolicy> Ꮡin, ж<CompositePodGroupSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Basic != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑBasic, Ꮡout.ᏑBasic);
        outΔ1.ValueSlot = @new<CompositeBasicSchedulingPolicy>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Gang != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGang, Ꮡout.ᏑGang);
        outΔ2.ValueSlot = @new<CompositeGangSchedulingPolicy>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<CompositePodGroupSchedulingPolicy> DeepCopy⁔(/*this*/ ж<CompositePodGroupSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupSpec> Ꮡin, ж<CompositePodGroupSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParentCompositePodGroupName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParentCompositePodGroupName, Ꮡout.ᏑParentCompositePodGroupName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.WorkloadRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑWorkloadRef, Ꮡout.ᏑWorkloadRef);
        outΔ2.ValueSlot = @new<WorkloadReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    Ꮡin.ᏑSchedulingPolicy.DeepCopyInto(Ꮡout.ᏑSchedulingPolicy);
    if (@in.SchedulingConstraints != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑSchedulingConstraints, Ꮡout.ᏑSchedulingConstraints);
        outΔ3.ValueSlot = @new<CompositePodGroupSchedulingConstraints>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.DisruptionMode != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑDisruptionMode, Ꮡout.ᏑDisruptionMode);
        outΔ4.ValueSlot = @new<CompositeDisruptionMode>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.Priority != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ5.ValueSlot = @new<int32>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.PreemptionPolicy != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ6.ValueSlot = @new<PreemptionPolicy>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    return;
}

internal static ж<CompositePodGroupSpec> DeepCopy⁔(/*this*/ ж<CompositePodGroupSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupStatus> Ꮡin, ж<CompositePodGroupStatus> Ꮡout) {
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
    return;
}

internal static ж<CompositePodGroupStatus> DeepCopy⁔(/*this*/ ж<CompositePodGroupStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CompositePodGroupTemplate> Ꮡin, ж<CompositePodGroupTemplate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑSchedulingPolicy.DeepCopyInto(Ꮡout.ᏑSchedulingPolicy);
    if (@in.SchedulingConstraints != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSchedulingConstraints, Ꮡout.ᏑSchedulingConstraints);
        outΔ1.ValueSlot = @new<CompositePodGroupSchedulingConstraints>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.DisruptionMode != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDisruptionMode, Ꮡout.ᏑDisruptionMode);
        outΔ2.ValueSlot = @new<CompositeDisruptionMode>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Priority != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.PreemptionPolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ4.ValueSlot = @new<PreemptionPolicy>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.PodGroupTemplates != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑPodGroupTemplates, Ꮡout.ᏑPodGroupTemplates);
        outΔ5.ValueSlot = new slice<PodGroupTemplate>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    if (@in.CompositePodGroupTemplates != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑCompositePodGroupTemplates, Ꮡout.ᏑCompositePodGroupTemplates);
        outΔ6.ValueSlot = new slice<CompositePodGroupTemplate>(len(inΔ6.ValueSlot));
        foreach (var i in range(len(inΔ6.ValueSlot))) {
            Ꮡ((inΔ6.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ6.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CompositePodGroupTemplate> DeepCopy⁔(/*this*/ ж<CompositePodGroupTemplate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CompositePodGroupTemplate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DisruptionMode> Ꮡin, ж<DisruptionMode> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Single != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSingle, Ꮡout.ᏑSingle);
        outΔ1.ValueSlot = @new<SingleDisruptionMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.All != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAll, Ꮡout.ᏑAll);
        outΔ2.ValueSlot = @new<AllDisruptionMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<DisruptionMode> DeepCopy⁔(/*this*/ ж<DisruptionMode> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DisruptionMode>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GangSchedulingPolicy @in, ж<GangSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GangSchedulingPolicy> DeepCopy⁔(/*this*/ ж<GangSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GangSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroup> Ꮡin, ж<PodGroup> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<PodGroup> DeepCopy⁔(/*this*/ ж<PodGroup> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroup>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodGroup> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodGroupжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupList> Ꮡin, ж<PodGroupList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PodGroup>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodGroupList> DeepCopy⁔(/*this*/ ж<PodGroupList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PodGroupList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PodGroupListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupResourceClaim> Ꮡin, ж<PodGroupResourceClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceClaimName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceClaimName, Ꮡout.ᏑResourceClaimName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceClaimTemplateName != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceClaimTemplateName, Ꮡout.ᏑResourceClaimTemplateName);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<PodGroupResourceClaim> DeepCopy⁔(/*this*/ ж<PodGroupResourceClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupResourceClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupResourceClaimStatus> Ꮡin, ж<PodGroupResourceClaimStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceClaimName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceClaimName, Ꮡout.ᏑResourceClaimName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<PodGroupResourceClaimStatus> DeepCopy⁔(/*this*/ ж<PodGroupResourceClaimStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupResourceClaimStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupSchedulingConstraints> Ꮡin, ж<PodGroupSchedulingConstraints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Topology != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTopology, Ꮡout.ᏑTopology);
        outΔ1.ValueSlot = new slice<TopologyConstraint>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<PodGroupSchedulingConstraints> DeepCopy⁔(/*this*/ ж<PodGroupSchedulingConstraints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupSchedulingConstraints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupSchedulingPolicy> Ꮡin, ж<PodGroupSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Basic != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑBasic, Ꮡout.ᏑBasic);
        outΔ1.ValueSlot = @new<BasicSchedulingPolicy>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Gang != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGang, Ꮡout.ᏑGang);
        outΔ2.ValueSlot = @new<GangSchedulingPolicy>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<PodGroupSchedulingPolicy> DeepCopy⁔(/*this*/ ж<PodGroupSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupSpec> Ꮡin, ж<PodGroupSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ParentCompositePodGroupName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParentCompositePodGroupName, Ꮡout.ᏑParentCompositePodGroupName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.WorkloadRef != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑWorkloadRef, Ꮡout.ᏑWorkloadRef);
        outΔ2.ValueSlot = @new<WorkloadReference>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    Ꮡin.ᏑSchedulingPolicy.DeepCopyInto(Ꮡout.ᏑSchedulingPolicy);
    if (@in.SchedulingConstraints != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑSchedulingConstraints, Ꮡout.ᏑSchedulingConstraints);
        outΔ3.ValueSlot = @new<PodGroupSchedulingConstraints>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.ResourceClaims != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑResourceClaims, Ꮡout.ᏑResourceClaims);
        outΔ4.ValueSlot = new slice<PodGroupResourceClaim>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    if (@in.DisruptionMode != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑDisruptionMode, Ꮡout.ᏑDisruptionMode);
        outΔ5.ValueSlot = @new<DisruptionMode>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.Priority != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ6.ValueSlot = @new<int32>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.PreemptionPolicy != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ7.ValueSlot = @new<PreemptionPolicy>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<PodGroupSpec> DeepCopy⁔(/*this*/ ж<PodGroupSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupStatus> Ꮡin, ж<PodGroupStatus> Ꮡout) {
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
    if (@in.ResourceClaimStatuses != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceClaimStatuses, Ꮡout.ᏑResourceClaimStatuses);
        outΔ2.ValueSlot = new slice<PodGroupResourceClaimStatus>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodGroupStatus> DeepCopy⁔(/*this*/ ж<PodGroupStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodGroupTemplate> Ꮡin, ж<PodGroupTemplate> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑSchedulingPolicy.DeepCopyInto(Ꮡout.ᏑSchedulingPolicy);
    if (@in.SchedulingConstraints != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSchedulingConstraints, Ꮡout.ᏑSchedulingConstraints);
        outΔ1.ValueSlot = @new<PodGroupSchedulingConstraints>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.ResourceClaims != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceClaims, Ꮡout.ᏑResourceClaims);
        outΔ2.ValueSlot = new slice<PodGroupResourceClaim>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.DisruptionMode != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDisruptionMode, Ꮡout.ᏑDisruptionMode);
        outΔ3.ValueSlot = @new<DisruptionMode>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.Priority != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑPriority, Ꮡout.ᏑPriority);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.PreemptionPolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑPreemptionPolicy, Ꮡout.ᏑPreemptionPolicy);
        outΔ5.ValueSlot = @new<PreemptionPolicy>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<PodGroupTemplate> DeepCopy⁔(/*this*/ ж<PodGroupTemplate> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodGroupTemplate>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SingleCompositeDisruptionMode @in, ж<SingleCompositeDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SingleCompositeDisruptionMode> DeepCopy⁔(/*this*/ ж<SingleCompositeDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SingleCompositeDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref SingleDisruptionMode @in, ж<SingleDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<SingleDisruptionMode> DeepCopy⁔(/*this*/ ж<SingleDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SingleDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref TopologyConstraint @in, ж<TopologyConstraint> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<TopologyConstraint> DeepCopy⁔(/*this*/ ж<TopologyConstraint> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TopologyConstraint>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref TypedLocalObjectReference @in, ж<TypedLocalObjectReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<TypedLocalObjectReference> DeepCopy⁔(/*this*/ ж<TypedLocalObjectReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TypedLocalObjectReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Workload> Ꮡin, ж<Workload> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<Workload> DeepCopy⁔(/*this*/ ж<Workload> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Workload>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Workload> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new WorkloadжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadCompositePodGroupAllDisruptionMode @in, ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadCompositePodGroupAllDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupAllDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupAllDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadCompositePodGroupBasicSchedulingPolicy @in, ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadCompositePodGroupBasicSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupBasicSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupBasicSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadCompositePodGroupDisruptionMode> Ꮡin, ж<WorkloadCompositePodGroupDisruptionMode> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Single != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSingle, Ꮡout.ᏑSingle);
        outΔ1.ValueSlot = @new<WorkloadCompositePodGroupSingleDisruptionMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.All != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAll, Ꮡout.ᏑAll);
        outΔ2.ValueSlot = @new<WorkloadCompositePodGroupAllDisruptionMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<WorkloadCompositePodGroupDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupDisruptionMode> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupDisruptionMode>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡin, ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MinGroupCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMinGroupCount, Ꮡout.ᏑMinGroupCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<WorkloadCompositePodGroupGangSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupGangSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupGangSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡin, ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Topology != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTopology, Ꮡout.ᏑTopology);
        outΔ1.ValueSlot = new slice<TopologyConstraint>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<WorkloadCompositePodGroupSchedulingConstraints> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupSchedulingConstraints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupSchedulingConstraints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡin, ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Basic != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑBasic, Ꮡout.ᏑBasic);
        outΔ1.ValueSlot = @new<WorkloadCompositePodGroupBasicSchedulingPolicy>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Gang != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGang, Ꮡout.ᏑGang);
        outΔ2.ValueSlot = @new<WorkloadCompositePodGroupGangSchedulingPolicy>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<WorkloadCompositePodGroupSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadCompositePodGroupSingleDisruptionMode @in, ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadCompositePodGroupSingleDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadCompositePodGroupSingleDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadCompositePodGroupSingleDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadList> Ꮡin, ж<WorkloadList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Workload>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<WorkloadList> DeepCopy⁔(/*this*/ ж<WorkloadList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<WorkloadList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new WorkloadListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadPodGroupAllDisruptionMode @in, ж<WorkloadPodGroupAllDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadPodGroupAllDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupAllDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupAllDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadPodGroupBasicSchedulingPolicy @in, ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadPodGroupBasicSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupBasicSchedulingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupBasicSchedulingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadPodGroupDisruptionMode> Ꮡin, ж<WorkloadPodGroupDisruptionMode> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Single != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSingle, Ꮡout.ᏑSingle);
        outΔ1.ValueSlot = @new<WorkloadPodGroupSingleDisruptionMode>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.All != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAll, Ꮡout.ᏑAll);
        outΔ2.ValueSlot = @new<WorkloadPodGroupAllDisruptionMode>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<WorkloadPodGroupDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupDisruptionMode> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupDisruptionMode>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡin, ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MinCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMinCount, Ꮡout.ᏑMinCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<WorkloadPodGroupGangSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupGangSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupGangSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadPodGroupResourceClaim> Ꮡin, ж<WorkloadPodGroupResourceClaim> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ResourceClaimName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResourceClaimName, Ꮡout.ᏑResourceClaimName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceClaimTemplateName != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceClaimTemplateName, Ꮡout.ᏑResourceClaimTemplateName);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<WorkloadPodGroupResourceClaim> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupResourceClaim> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupResourceClaim>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadPodGroupSchedulingConstraints> Ꮡin, ж<WorkloadPodGroupSchedulingConstraints> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Topology != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTopology, Ꮡout.ᏑTopology);
        outΔ1.ValueSlot = new slice<TopologyConstraint>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<WorkloadPodGroupSchedulingConstraints> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupSchedulingConstraints> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupSchedulingConstraints>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadPodGroupSchedulingPolicy> Ꮡin, ж<WorkloadPodGroupSchedulingPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Basic != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑBasic, Ꮡout.ᏑBasic);
        outΔ1.ValueSlot = @new<WorkloadPodGroupBasicSchedulingPolicy>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Gang != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑGang, Ꮡout.ᏑGang);
        outΔ2.ValueSlot = @new<WorkloadPodGroupGangSchedulingPolicy>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<WorkloadPodGroupSchedulingPolicy> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupSchedulingPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupSchedulingPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadPodGroupSingleDisruptionMode @in, ж<WorkloadPodGroupSingleDisruptionMode> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadPodGroupSingleDisruptionMode> DeepCopy⁔(/*this*/ ж<WorkloadPodGroupSingleDisruptionMode> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadPodGroupSingleDisruptionMode>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref WorkloadReference @in, ж<WorkloadReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<WorkloadReference> DeepCopy⁔(/*this*/ ж<WorkloadReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WorkloadSpec> Ꮡin, ж<WorkloadSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ControllerRef != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑControllerRef, Ꮡout.ᏑControllerRef);
        outΔ1.ValueSlot = @new<TypedLocalObjectReference>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.PodGroupTemplates != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPodGroupTemplates, Ꮡout.ᏑPodGroupTemplates);
        outΔ2.ValueSlot = new slice<PodGroupTemplate>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.CompositePodGroupTemplates != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCompositePodGroupTemplates, Ꮡout.ᏑCompositePodGroupTemplates);
        outΔ3.ValueSlot = new slice<CompositePodGroupTemplate>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    return;
}

internal static ж<WorkloadSpec> DeepCopy⁔(/*this*/ ж<WorkloadSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WorkloadSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1alpha3_package
