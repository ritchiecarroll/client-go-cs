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

namespace go.k8s.io.apimachinery.pkg.apis.meta;

using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<APIGroup> Ꮡin, ж<APIGroup> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Versions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVersions, Ꮡout.ᏑVersions);
        outΔ1.ValueSlot = new slice<GroupVersionForDiscovery>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    @out.PreferredVersion = @in.PreferredVersion;
    if (@in.ServerAddressByClientCIDRs != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑServerAddressByClientCIDRs, Ꮡout.ᏑServerAddressByClientCIDRs);
        outΔ2.ValueSlot = new slice<ServerAddressByClientCIDR>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<APIGroup> DeepCopy⁔(/*this*/ ж<APIGroup> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIGroup>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIGroup> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIGroupжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIGroupList> Ꮡin, ж<APIGroupList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Groups != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑGroups, Ꮡout.ᏑGroups);
        outΔ1.ValueSlot = new slice<APIGroup>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIGroupList> DeepCopy⁔(/*this*/ ж<APIGroupList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIGroupList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIGroupList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIGroupListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIResource> Ꮡin, ж<APIResource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Verbs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ1.ValueSlot = new Verbs(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ShortNames != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑShortNames, Ꮡout.ᏑShortNames);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Categories != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCategories, Ꮡout.ᏑCategories);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<APIResource> DeepCopy⁔(/*this*/ ж<APIResource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIResource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIResourceList> Ꮡin, ж<APIResourceList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.APIResources != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑAPIResources, Ꮡout.ᏑAPIResources);
        outΔ1.ValueSlot = new slice<APIResource>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<APIResourceList> DeepCopy⁔(/*this*/ ж<APIResourceList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIResourceList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIResourceList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIResourceListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<APIVersions> Ꮡin, ж<APIVersions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.Versions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVersions, Ꮡout.ᏑVersions);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.ServerAddressByClientCIDRs != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑServerAddressByClientCIDRs, Ꮡout.ᏑServerAddressByClientCIDRs);
        outΔ2.ValueSlot = new slice<ServerAddressByClientCIDR>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<APIVersions> DeepCopy⁔(/*this*/ ж<APIVersions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<APIVersions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<APIVersions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new APIVersionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ApplyOptions> Ꮡin, ж<ApplyOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.DryRun != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<ApplyOptions> DeepCopy⁔(/*this*/ ж<ApplyOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ApplyOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Condition @in, ж<Condition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<Condition> DeepCopy⁔(/*this*/ ж<Condition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Condition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CreateOptions> Ꮡin, ж<CreateOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.DryRun != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<CreateOptions> DeepCopy⁔(/*this*/ ж<CreateOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CreateOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CreateOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CreateOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeleteOptions> Ꮡin, ж<DeleteOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.GracePeriodSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑGracePeriodSeconds, Ꮡout.ᏑGracePeriodSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Preconditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPreconditions, Ꮡout.ᏑPreconditions);
        outΔ2.ValueSlot = @new<Preconditions>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.OrphanDependents != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑOrphanDependents, Ꮡout.ᏑOrphanDependents);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.PropagationPolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑPropagationPolicy, Ꮡout.ᏑPropagationPolicy);
        outΔ4.ValueSlot = @new<DeletionPropagation>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.DryRun != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    if (@in.IgnoreStoreReadErrorWithClusterBreakingPotential != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑIgnoreStoreReadErrorWithClusterBreakingPotential, Ꮡout.ᏑIgnoreStoreReadErrorWithClusterBreakingPotential);
        outΔ6.ValueSlot = @new<bool>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    return;
}

internal static ж<DeleteOptions> DeepCopy⁔(/*this*/ ж<DeleteOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeleteOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeleteOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeleteOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref Duration @in, ж<Duration> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Duration> DeepCopy⁔(/*this*/ ж<Duration> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Duration>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<FieldSelectorRequirement> Ꮡin, ж<FieldSelectorRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<FieldSelectorRequirement> DeepCopy⁔(/*this*/ ж<FieldSelectorRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<FieldSelectorRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GetOptions @in, ж<GetOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<GetOptions> DeepCopy⁔(/*this*/ ж<GetOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GetOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<GetOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new GetOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupKind @in, ж<GroupKind> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupKind> DeepCopy⁔(/*this*/ ж<GroupKind> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupKind>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupResource @in, ж<GroupResource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupResource> DeepCopy⁔(/*this*/ ж<GroupResource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupResource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupVersion @in, ж<GroupVersion> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupVersion> DeepCopy⁔(/*this*/ ж<GroupVersion> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupVersion>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupVersionForDiscovery @in, ж<GroupVersionForDiscovery> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupVersionForDiscovery> DeepCopy⁔(/*this*/ ж<GroupVersionForDiscovery> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupVersionForDiscovery>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupVersionKind @in, ж<GroupVersionKind> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupVersionKind> DeepCopy⁔(/*this*/ ж<GroupVersionKind> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupVersionKind>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref GroupVersionResource @in, ж<GroupVersionResource> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<GroupVersionResource> DeepCopy⁔(/*this*/ ж<GroupVersionResource> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<GroupVersionResource>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static partial void DeepCopyInto⁔(/*this*/ ref InternalEvent @in, ж<InternalEvent> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Object != nil) {
        @out.Object = @in.Object.DeepCopyObject();
    }
    return;
}

internal static ж<InternalEvent> DeepCopy⁔(/*this*/ ж<InternalEvent> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<InternalEvent>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LabelSelector> Ꮡin, ж<LabelSelector> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MatchLabels != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMatchLabels, Ꮡout.ᏑMatchLabels);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    if (@in.MatchExpressions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMatchExpressions, Ꮡout.ᏑMatchExpressions);
        outΔ2.ValueSlot = new slice<LabelSelectorRequirement>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<LabelSelector> DeepCopy⁔(/*this*/ ж<LabelSelector> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LabelSelector>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<LabelSelectorRequirement> Ꮡin, ж<LabelSelectorRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Values != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<LabelSelectorRequirement> DeepCopy⁔(/*this*/ ж<LabelSelectorRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<LabelSelectorRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<List> Ꮡin, ж<List> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<runtime.RawExtension>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<List> DeepCopy⁔(/*this*/ ж<List> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<List>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<List> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ListMeta> Ꮡin, ж<ListMeta> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RemainingItemCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRemainingItemCount, Ꮡout.ᏑRemainingItemCount);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ShardInfo != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑShardInfo, Ꮡout.ᏑShardInfo);
        outΔ2.ValueSlot = @new<ShardInfo>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ListMeta> DeepCopy⁔(/*this*/ ж<ListMeta> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ListMeta>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ListOptions> Ꮡin, ж<ListOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.TimeoutSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeoutSeconds, Ꮡout.ᏑTimeoutSeconds);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SendInitialEvents != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSendInitialEvents, Ꮡout.ᏑSendInitialEvents);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<ListOptions> DeepCopy⁔(/*this*/ ж<ListOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ListOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ListOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ListOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ManagedFieldsEntry> Ꮡin, ж<ManagedFieldsEntry> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Time != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTime, Ꮡout.ᏑTime);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    if (@in.FieldsV1 != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFieldsV1, Ꮡout.ᏑFieldsV1);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<ManagedFieldsEntry> DeepCopy⁔(/*this*/ ж<ManagedFieldsEntry> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ManagedFieldsEntry>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static ж<MicroTime> DeepCopy⁔(/*this*/ ж<MicroTime> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MicroTime>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectMeta> Ꮡin, ж<ObjectMeta> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.CreationTimestamp.DeepCopyInto(Ꮡout.ᏑCreationTimestamp);
    if (@in.DeletionTimestamp != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDeletionTimestamp, Ꮡout.ᏑDeletionTimestamp);
        outΔ1.ValueSlot = (inΔ1.ValueSlot).DeepCopy();
    }
    if (@in.DeletionGracePeriodSeconds != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑDeletionGracePeriodSeconds, Ꮡout.ᏑDeletionGracePeriodSeconds);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Labels != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑLabels, Ꮡout.ᏑLabels);
        outΔ3.ValueSlot = new map<@string, @string>(len(inΔ3.ValueSlot));
        foreach (var (key, val) in inΔ3.ValueSlot) {
            (outΔ3.ValueSlot)[key] = val;
        }
    }
    if (@in.Annotations != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑAnnotations, Ꮡout.ᏑAnnotations);
        outΔ4.ValueSlot = new map<@string, @string>(len(inΔ4.ValueSlot));
        foreach (var (key, val) in inΔ4.ValueSlot) {
            (outΔ4.ValueSlot)[key] = val;
        }
    }
    if (@in.OwnerReferences != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑOwnerReferences, Ꮡout.ᏑOwnerReferences);
        outΔ5.ValueSlot = new slice<OwnerReference>(len(inΔ5.ValueSlot));
        foreach (var i in range(len(inΔ5.ValueSlot))) {
            Ꮡ((inΔ5.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ5.ValueSlot), i));
        }
    }
    if (@in.Finalizers != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑFinalizers, Ꮡout.ᏑFinalizers);
        outΔ6.ValueSlot = new slice<@string>(len(inΔ6.ValueSlot));
        copy(outΔ6.ValueSlot, inΔ6.ValueSlot);
    }
    if (@in.ManagedFields != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑManagedFields, Ꮡout.ᏑManagedFields);
        outΔ7.ValueSlot = new slice<ManagedFieldsEntry>(len(inΔ7.ValueSlot));
        foreach (var i in range(len(inΔ7.ValueSlot))) {
            Ꮡ((inΔ7.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ7.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ObjectMeta> DeepCopy⁔(/*this*/ ж<ObjectMeta> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectMeta>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<OwnerReference> Ꮡin, ж<OwnerReference> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Controller != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑController, Ꮡout.ᏑController);
        outΔ1.ValueSlot = @new<bool>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.BlockOwnerDeletion != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑBlockOwnerDeletion, Ꮡout.ᏑBlockOwnerDeletion);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<OwnerReference> DeepCopy⁔(/*this*/ ж<OwnerReference> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<OwnerReference>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PartialObjectMetadata> Ꮡin, ж<PartialObjectMetadata> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    return;
}

internal static ж<PartialObjectMetadata> DeepCopy⁔(/*this*/ ж<PartialObjectMetadata> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PartialObjectMetadata>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PartialObjectMetadata> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PartialObjectMetadataжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PartialObjectMetadataList> Ꮡin, ж<PartialObjectMetadataList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<PartialObjectMetadata>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PartialObjectMetadataList> DeepCopy⁔(/*this*/ ж<PartialObjectMetadataList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PartialObjectMetadataList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PartialObjectMetadataList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PartialObjectMetadataListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref Patch @in, ж<Patch> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Patch> DeepCopy⁔(/*this*/ ж<Patch> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Patch>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PatchOptions> Ꮡin, ж<PatchOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.DryRun != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Force != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑForce, Ꮡout.ᏑForce);
        outΔ2.ValueSlot = @new<bool>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<PatchOptions> DeepCopy⁔(/*this*/ ж<PatchOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PatchOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<PatchOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new PatchOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Preconditions> Ꮡin, ж<Preconditions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.UID != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑUID, Ꮡout.ᏑUID);
        outΔ1.ValueSlot = @new<types.UID>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.ResourceVersion != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑResourceVersion, Ꮡout.ᏑResourceVersion);
        outΔ2.ValueSlot = @new<@string>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<Preconditions> DeepCopy⁔(/*this*/ ж<Preconditions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Preconditions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RootPaths> Ꮡin, ж<RootPaths> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Paths != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPaths, Ꮡout.ᏑPaths);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<RootPaths> DeepCopy⁔(/*this*/ ж<RootPaths> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RootPaths>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ServerAddressByClientCIDR @in, ж<ServerAddressByClientCIDR> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ServerAddressByClientCIDR> DeepCopy⁔(/*this*/ ж<ServerAddressByClientCIDR> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ServerAddressByClientCIDR>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ShardInfo @in, ж<ShardInfo> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ShardInfo> DeepCopy⁔(/*this*/ ж<ShardInfo> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ShardInfo>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Status> Ꮡin, ж<Status> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Details != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDetails, Ꮡout.ᏑDetails);
        outΔ1.ValueSlot = @new<StatusDetails>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<Status> DeepCopy⁔(/*this*/ ж<Status> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Status>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Status> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StatusжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StatusCause @in, ж<StatusCause> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<StatusCause> DeepCopy⁔(/*this*/ ж<StatusCause> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatusCause>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StatusDetails> Ꮡin, ж<StatusDetails> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Causes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCauses, Ꮡout.ᏑCauses);
        outΔ1.ValueSlot = new slice<StatusCause>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<StatusDetails> DeepCopy⁔(/*this*/ ж<StatusDetails> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatusDetails>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Table> Ꮡin, ж<Table> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.ColumnDefinitions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑColumnDefinitions, Ꮡout.ᏑColumnDefinitions);
        outΔ1.ValueSlot = new slice<TableColumnDefinition>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Rows != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRows, Ꮡout.ᏑRows);
        outΔ2.ValueSlot = new slice<TableRow>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Table> DeepCopy⁔(/*this*/ ж<Table> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Table>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Table> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new TableжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref TableColumnDefinition @in, ж<TableColumnDefinition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<TableColumnDefinition> DeepCopy⁔(/*this*/ ж<TableColumnDefinition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TableColumnDefinition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref TableOptions @in, ж<TableOptions> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    return;
}

internal static ж<TableOptions> DeepCopy⁔(/*this*/ ж<TableOptions> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TableOptions>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<TableOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new TableOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<TableRow> Ꮡin, ж<TableRow> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    var clone = Ꮡin.DeepCopy();
    @out = clone.Value;
    return;
}

internal static void DeepCopyInto⁔(/*this*/ ref TableRowCondition @in, ж<TableRowCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<TableRowCondition> DeepCopy⁔(/*this*/ ж<TableRowCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<TableRowCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static ж<Time> DeepCopy⁔(/*this*/ ж<Time> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Time>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Timestamp @in, ж<Timestamp> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Timestamp> DeepCopy⁔(/*this*/ ж<Timestamp> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Timestamp>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<UpdateOptions> Ꮡin, ж<UpdateOptions> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.DryRun != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑDryRun, Ꮡout.ᏑDryRun);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<UpdateOptions> DeepCopy⁔(/*this*/ ж<UpdateOptions> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UpdateOptions>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<UpdateOptions> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new UpdateOptionsжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ Verbs @inʗp, ж<Verbs> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();
    ref var @in = ref heap(@inʗp, out var Ꮡin);

    {
        var inΔ1 = Ꮡin;
        @out = new Verbs(len(inΔ1.ValueSlot));
        copy(@out, inΔ1.ValueSlot);
        return;
    }
}

internal static Verbs DeepCopy⁔(/*this*/ Verbs @in) {
    if (@in == nil) {
        return default;
    }
    var @out = @new<Verbs>();
    @in.DeepCopyInto(@out);
    return @out.ValueSlot;
}

internal static void DeepCopyInto⁔(/*this*/ ж<WatchEvent> Ꮡin, ж<WatchEvent> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑObject.DeepCopyInto(Ꮡout.ᏑObject);
    return;
}

internal static ж<WatchEvent> DeepCopy⁔(/*this*/ ж<WatchEvent> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<WatchEvent>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<WatchEvent> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new WatchEventжObject(c);
    }
    return default;
}

} // end v1_package
