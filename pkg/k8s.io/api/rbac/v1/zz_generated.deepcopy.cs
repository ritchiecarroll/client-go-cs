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

namespace go.k8s.io.api.rbac;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<AggregationRule> Ꮡin, ж<AggregationRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ClusterRoleSelectors != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑClusterRoleSelectors, Ꮡout.ᏑClusterRoleSelectors);
        outΔ1.ValueSlot = new slice<metav1.LabelSelector>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<AggregationRule> DeepCopy⁔(/*this*/ ж<AggregationRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<AggregationRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterRole> Ꮡin, ж<ClusterRole> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<PolicyRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.AggregationRule != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAggregationRule, Ꮡout.ᏑAggregationRule);
        outΔ2.ValueSlot = @new<AggregationRule>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<ClusterRole> DeepCopy⁔(/*this*/ ж<ClusterRole> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterRole>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterRole> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterRoleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterRoleBinding> Ꮡin, ж<ClusterRoleBinding> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Subjects != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSubjects, Ꮡout.ᏑSubjects);
        outΔ1.ValueSlot = new slice<Subject>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    @out.RoleRef = @in.RoleRef;
    return;
}

internal static ж<ClusterRoleBinding> DeepCopy⁔(/*this*/ ж<ClusterRoleBinding> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterRoleBinding>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterRoleBinding> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterRoleBindingжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterRoleBindingList> Ꮡin, ж<ClusterRoleBindingList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ClusterRoleBinding>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ClusterRoleBindingList> DeepCopy⁔(/*this*/ ж<ClusterRoleBindingList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterRoleBindingList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterRoleBindingList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterRoleBindingListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ClusterRoleList> Ꮡin, ж<ClusterRoleList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ClusterRole>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ClusterRoleList> DeepCopy⁔(/*this*/ ж<ClusterRoleList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ClusterRoleList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ClusterRoleList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ClusterRoleListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PolicyRule> Ꮡin, ж<PolicyRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Verbs != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑVerbs, Ꮡout.ᏑVerbs);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.APIGroups != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAPIGroups, Ꮡout.ᏑAPIGroups);
        outΔ2.ValueSlot = new slice<@string>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    if (@in.Resources != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResources, Ꮡout.ᏑResources);
        outΔ3.ValueSlot = new slice<@string>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.ResourceNames != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑResourceNames, Ꮡout.ᏑResourceNames);
        outΔ4.ValueSlot = new slice<@string>(len(inΔ4.ValueSlot));
        copy(outΔ4.ValueSlot, inΔ4.ValueSlot);
    }
    if (@in.NonResourceURLs != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑNonResourceURLs, Ꮡout.ᏑNonResourceURLs);
        outΔ5.ValueSlot = new slice<@string>(len(inΔ5.ValueSlot));
        copy(outΔ5.ValueSlot, inΔ5.ValueSlot);
    }
    return;
}

internal static ж<PolicyRule> DeepCopy⁔(/*this*/ ж<PolicyRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PolicyRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Role> Ꮡin, ж<Role> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<PolicyRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<Role> DeepCopy⁔(/*this*/ ж<Role> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Role>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Role> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RoleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RoleBinding> Ꮡin, ж<RoleBinding> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    if (@in.Subjects != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSubjects, Ꮡout.ᏑSubjects);
        outΔ1.ValueSlot = new slice<Subject>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    @out.RoleRef = @in.RoleRef;
    return;
}

internal static ж<RoleBinding> DeepCopy⁔(/*this*/ ж<RoleBinding> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RoleBinding>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RoleBinding> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RoleBindingжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RoleBindingList> Ꮡin, ж<RoleBindingList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<RoleBinding>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<RoleBindingList> DeepCopy⁔(/*this*/ ж<RoleBindingList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RoleBindingList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RoleBindingList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RoleBindingListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RoleList> Ꮡin, ж<RoleList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Role>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<RoleList> DeepCopy⁔(/*this*/ ж<RoleList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RoleList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<RoleList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new RoleListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref RoleRef @in, ж<RoleRef> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<RoleRef> DeepCopy⁔(/*this*/ ж<RoleRef> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RoleRef>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref Subject @in, ж<Subject> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<Subject> DeepCopy⁔(/*this*/ ж<Subject> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Subject>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
