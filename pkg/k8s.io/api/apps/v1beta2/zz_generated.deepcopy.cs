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

namespace go.k8s.io.api.apps;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta2_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ControllerRevision> Ꮡin, ж<ControllerRevision> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑData.DeepCopyInto(Ꮡout.ᏑData);
    return;
}

internal static ж<ControllerRevision> DeepCopy⁔(/*this*/ ж<ControllerRevision> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ControllerRevision>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ControllerRevision> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ControllerRevisionжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ControllerRevisionList> Ꮡin, ж<ControllerRevisionList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ControllerRevision>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ControllerRevisionList> DeepCopy⁔(/*this*/ ж<ControllerRevisionList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ControllerRevisionList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ControllerRevisionList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ControllerRevisionListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DaemonSet> Ꮡin, ж<DaemonSet> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<DaemonSet> DeepCopy⁔(/*this*/ ж<DaemonSet> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSet>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DaemonSet> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DaemonSetжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref DaemonSetCondition @in, ж<DaemonSetCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<DaemonSetCondition> DeepCopy⁔(/*this*/ ж<DaemonSetCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSetCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DaemonSetList> Ꮡin, ж<DaemonSetList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<DaemonSet>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DaemonSetList> DeepCopy⁔(/*this*/ ж<DaemonSetList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSetList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DaemonSetList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DaemonSetListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DaemonSetSpec> Ꮡin, ж<DaemonSetSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<v1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    Ꮡin.ᏑUpdateStrategy.DeepCopyInto(Ꮡout.ᏑUpdateStrategy);
    if (@in.RevisionHistoryLimit != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑRevisionHistoryLimit, Ꮡout.ᏑRevisionHistoryLimit);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<DaemonSetSpec> DeepCopy⁔(/*this*/ ж<DaemonSetSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSetSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DaemonSetStatus> Ꮡin, ж<DaemonSetStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CollisionCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCollisionCount, Ꮡout.ᏑCollisionCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<DaemonSetCondition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DaemonSetStatus> DeepCopy⁔(/*this*/ ж<DaemonSetStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSetStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DaemonSetUpdateStrategy> Ꮡin, ж<DaemonSetUpdateStrategy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RollingUpdate != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRollingUpdate, Ꮡout.ᏑRollingUpdate);
        outΔ1.ValueSlot = @new<RollingUpdateDaemonSet>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<DaemonSetUpdateStrategy> DeepCopy⁔(/*this*/ ж<DaemonSetUpdateStrategy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DaemonSetUpdateStrategy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Deployment> Ꮡin, ж<Deployment> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Deployment> DeepCopy⁔(/*this*/ ж<Deployment> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Deployment>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Deployment> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeploymentжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref DeploymentCondition @in, ж<DeploymentCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastUpdateTime.DeepCopyInto(Ꮡout.ᏑLastUpdateTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<DeploymentCondition> DeepCopy⁔(/*this*/ ж<DeploymentCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeploymentList> Ꮡin, ж<DeploymentList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Deployment>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<DeploymentList> DeepCopy⁔(/*this*/ ж<DeploymentList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeploymentList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeploymentListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeploymentSpec> Ꮡin, ж<DeploymentSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Replicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReplicas, Ꮡout.ᏑReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = @new<v1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    Ꮡin.ᏑStrategy.DeepCopyInto(Ꮡout.ᏑStrategy);
    if (@in.RevisionHistoryLimit != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑRevisionHistoryLimit, Ꮡout.ᏑRevisionHistoryLimit);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.ProgressDeadlineSeconds != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑProgressDeadlineSeconds, Ꮡout.ᏑProgressDeadlineSeconds);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    return;
}

internal static ж<DeploymentSpec> DeepCopy⁔(/*this*/ ж<DeploymentSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeploymentStatus> Ꮡin, ж<DeploymentStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TerminatingReplicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTerminatingReplicas, Ꮡout.ᏑTerminatingReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<DeploymentCondition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.CollisionCount != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCollisionCount, Ꮡout.ᏑCollisionCount);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<DeploymentStatus> DeepCopy⁔(/*this*/ ж<DeploymentStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<DeploymentStrategy> Ꮡin, ж<DeploymentStrategy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RollingUpdate != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRollingUpdate, Ꮡout.ᏑRollingUpdate);
        outΔ1.ValueSlot = @new<RollingUpdateDeployment>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<DeploymentStrategy> DeepCopy⁔(/*this*/ ж<DeploymentStrategy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentStrategy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicaSet> Ꮡin, ж<ReplicaSet> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<ReplicaSet> DeepCopy⁔(/*this*/ ж<ReplicaSet> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicaSet>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ReplicaSet> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ReplicaSetжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ReplicaSetCondition @in, ж<ReplicaSetCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<ReplicaSetCondition> DeepCopy⁔(/*this*/ ж<ReplicaSetCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicaSetCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicaSetList> Ꮡin, ж<ReplicaSetList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<ReplicaSet>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ReplicaSetList> DeepCopy⁔(/*this*/ ж<ReplicaSetList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicaSetList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<ReplicaSetList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ReplicaSetListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicaSetSpec> Ꮡin, ж<ReplicaSetSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Replicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReplicas, Ꮡout.ᏑReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = @new<v1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    return;
}

internal static ж<ReplicaSetSpec> DeepCopy⁔(/*this*/ ж<ReplicaSetSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicaSetSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ReplicaSetStatus> Ꮡin, ж<ReplicaSetStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TerminatingReplicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTerminatingReplicas, Ꮡout.ᏑTerminatingReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<ReplicaSetCondition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<ReplicaSetStatus> DeepCopy⁔(/*this*/ ж<ReplicaSetStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ReplicaSetStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RollingUpdateDaemonSet> Ꮡin, ж<RollingUpdateDaemonSet> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MaxUnavailable != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMaxUnavailable, Ꮡout.ᏑMaxUnavailable);
        outΔ1.ValueSlot = @new<intstr.IntOrString>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MaxSurge != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMaxSurge, Ꮡout.ᏑMaxSurge);
        outΔ2.ValueSlot = @new<intstr.IntOrString>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<RollingUpdateDaemonSet> DeepCopy⁔(/*this*/ ж<RollingUpdateDaemonSet> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RollingUpdateDaemonSet>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RollingUpdateDeployment> Ꮡin, ж<RollingUpdateDeployment> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.MaxUnavailable != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMaxUnavailable, Ꮡout.ᏑMaxUnavailable);
        outΔ1.ValueSlot = @new<intstr.IntOrString>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MaxSurge != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMaxSurge, Ꮡout.ᏑMaxSurge);
        outΔ2.ValueSlot = @new<intstr.IntOrString>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<RollingUpdateDeployment> DeepCopy⁔(/*this*/ ж<RollingUpdateDeployment> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RollingUpdateDeployment>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<RollingUpdateStatefulSetStrategy> Ꮡin, ж<RollingUpdateStatefulSetStrategy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Partition != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPartition, Ꮡout.ᏑPartition);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.MaxUnavailable != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMaxUnavailable, Ꮡout.ᏑMaxUnavailable);
        outΔ2.ValueSlot = @new<intstr.IntOrString>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<RollingUpdateStatefulSetStrategy> DeepCopy⁔(/*this*/ ж<RollingUpdateStatefulSetStrategy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RollingUpdateStatefulSetStrategy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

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
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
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

internal static void DeepCopyInto⁔(/*this*/ ж<StatefulSet> Ꮡin, ж<StatefulSet> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<StatefulSet> DeepCopy⁔(/*this*/ ж<StatefulSet> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSet>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StatefulSet> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StatefulSetжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StatefulSetCondition @in, ж<StatefulSetCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<StatefulSetCondition> DeepCopy⁔(/*this*/ ж<StatefulSetCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StatefulSetList> Ꮡin, ж<StatefulSetList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<StatefulSet>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StatefulSetList> DeepCopy⁔(/*this*/ ж<StatefulSetList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<StatefulSetList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new StatefulSetListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref StatefulSetOrdinals @in, ж<StatefulSetOrdinals> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<StatefulSetOrdinals> DeepCopy⁔(/*this*/ ж<StatefulSetOrdinals> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetOrdinals>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref StatefulSetPersistentVolumeClaimRetentionPolicy @in, ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<StatefulSetPersistentVolumeClaimRetentionPolicy> DeepCopy⁔(/*this*/ ж<StatefulSetPersistentVolumeClaimRetentionPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetPersistentVolumeClaimRetentionPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StatefulSetSpec> Ꮡin, ж<StatefulSetSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Replicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑReplicas, Ꮡout.ᏑReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ2.ValueSlot = @new<v1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    if (@in.VolumeClaimTemplates != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑVolumeClaimTemplates, Ꮡout.ᏑVolumeClaimTemplates);
        outΔ3.ValueSlot = new slice<corev1.PersistentVolumeClaim>(len(inΔ3.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    Ꮡin.ᏑUpdateStrategy.DeepCopyInto(Ꮡout.ᏑUpdateStrategy);
    if (@in.RevisionHistoryLimit != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRevisionHistoryLimit, Ꮡout.ᏑRevisionHistoryLimit);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.PersistentVolumeClaimRetentionPolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑPersistentVolumeClaimRetentionPolicy, Ꮡout.ᏑPersistentVolumeClaimRetentionPolicy);
        outΔ5.ValueSlot = @new<StatefulSetPersistentVolumeClaimRetentionPolicy>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.Ordinals != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑOrdinals, Ꮡout.ᏑOrdinals);
        outΔ6.ValueSlot = @new<StatefulSetOrdinals>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    return;
}

internal static ж<StatefulSetSpec> DeepCopy⁔(/*this*/ ж<StatefulSetSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StatefulSetStatus> Ꮡin, ж<StatefulSetStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.CollisionCount != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCollisionCount, Ꮡout.ᏑCollisionCount);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Conditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ2.ValueSlot = new slice<StatefulSetCondition>(len(inΔ2.ValueSlot), () => new());
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            (inΔ2.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<StatefulSetStatus> DeepCopy⁔(/*this*/ ж<StatefulSetStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<StatefulSetUpdateStrategy> Ꮡin, ж<StatefulSetUpdateStrategy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.RollingUpdate != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRollingUpdate, Ꮡout.ᏑRollingUpdate);
        outΔ1.ValueSlot = @new<RollingUpdateStatefulSetStrategy>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<StatefulSetUpdateStrategy> DeepCopy⁔(/*this*/ ж<StatefulSetUpdateStrategy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<StatefulSetUpdateStrategy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1beta2_package
