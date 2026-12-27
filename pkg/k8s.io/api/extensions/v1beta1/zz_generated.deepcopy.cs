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

namespace go.k8s.io.api.extensions;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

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

internal static void DeepCopyInto⁔(/*this*/ ж<DeploymentRollback> Ꮡin, ж<DeploymentRollback> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    if (@in.UpdatedAnnotations != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑUpdatedAnnotations, Ꮡout.ᏑUpdatedAnnotations);
        outΔ1.ValueSlot = new map<@string, @string>(len(inΔ1.ValueSlot));
        foreach (var (key, val) in inΔ1.ValueSlot) {
            (outΔ1.ValueSlot)[key] = val;
        }
    }
    @out.RollbackTo = @in.RollbackTo;
    return;
}

internal static ж<DeploymentRollback> DeepCopy⁔(/*this*/ ж<DeploymentRollback> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<DeploymentRollback>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<DeploymentRollback> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new DeploymentRollbackжObject(c);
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
    if (@in.RollbackTo != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRollbackTo, Ꮡout.ᏑRollbackTo);
        outΔ4.ValueSlot = @new<RollbackConfig>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.ProgressDeadlineSeconds != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑProgressDeadlineSeconds, Ꮡout.ᏑProgressDeadlineSeconds);
        outΔ5.ValueSlot = @new<int32>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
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

internal static void DeepCopyInto⁔(/*this*/ ж<HTTPIngressPath> Ꮡin, ж<HTTPIngressPath> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PathType != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPathType, Ꮡout.ᏑPathType);
        outΔ1.ValueSlot = @new<PathType>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    Ꮡin.ᏑBackend.DeepCopyInto(Ꮡout.ᏑBackend);
    return;
}

internal static ж<HTTPIngressPath> DeepCopy⁔(/*this*/ ж<HTTPIngressPath> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPIngressPath>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡin, ж<HTTPIngressRuleValue> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Paths != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPaths, Ꮡout.ᏑPaths);
        outΔ1.ValueSlot = new slice<HTTPIngressPath>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<HTTPIngressRuleValue> DeepCopy⁔(/*this*/ ж<HTTPIngressRuleValue> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HTTPIngressRuleValue>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IPBlock> Ꮡin, ж<IPBlock> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Except != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑExcept, Ꮡout.ᏑExcept);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<IPBlock> DeepCopy⁔(/*this*/ ж<IPBlock> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IPBlock>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Ingress> Ꮡin, ж<Ingress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Ingress> DeepCopy⁔(/*this*/ ж<Ingress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Ingress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Ingress> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressBackend> Ꮡin, ж<IngressBackend> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.ServicePort = @in.ServicePort;
    if (@in.Resource != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑResource, Ꮡout.ᏑResource);
        outΔ1.ValueSlot = @new<corev1.TypedLocalObjectReference>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressBackend> DeepCopy⁔(/*this*/ ж<IngressBackend> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressBackend>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressList> Ꮡin, ж<IngressList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Ingress>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressList> DeepCopy⁔(/*this*/ ж<IngressList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<IngressList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new IngressListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡin, ж<IngressLoadBalancerIngress> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<IngressPortStatus>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressLoadBalancerIngress> DeepCopy⁔(/*this*/ ж<IngressLoadBalancerIngress> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressLoadBalancerIngress>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡin, ж<IngressLoadBalancerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ingress != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngress, Ꮡout.ᏑIngress);
        outΔ1.ValueSlot = new slice<IngressLoadBalancerIngress>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressLoadBalancerStatus> DeepCopy⁔(/*this*/ ж<IngressLoadBalancerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressLoadBalancerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressPortStatus> Ꮡin, ж<IngressPortStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Error != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑError, Ꮡout.ᏑError);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<IngressPortStatus> DeepCopy⁔(/*this*/ ж<IngressPortStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressPortStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressRule> Ꮡin, ж<IngressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑIngressRuleValue.DeepCopyInto(Ꮡout.ᏑIngressRuleValue);
    return;
}

internal static ж<IngressRule> DeepCopy⁔(/*this*/ ж<IngressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressRuleValue> Ꮡin, ж<IngressRuleValue> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.HTTP != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHTTP, Ꮡout.ᏑHTTP);
        outΔ1.ValueSlot = @new<HTTPIngressRuleValue>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressRuleValue> DeepCopy⁔(/*this*/ ж<IngressRuleValue> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressRuleValue>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressSpec> Ꮡin, ж<IngressSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.IngressClassName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngressClassName, Ꮡout.ᏑIngressClassName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Backend != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑBackend, Ꮡout.ᏑBackend);
        outΔ2.ValueSlot = @new<IngressBackend>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.TLS != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTLS, Ꮡout.ᏑTLS);
        outΔ3.ValueSlot = new slice<IngressTLS>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Rules != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ4.ValueSlot = new slice<IngressRule>(len(inΔ4.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    return;
}

internal static ж<IngressSpec> DeepCopy⁔(/*this*/ ж<IngressSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressStatus> Ꮡin, ж<IngressStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑLoadBalancer.DeepCopyInto(Ꮡout.ᏑLoadBalancer);
    return;
}

internal static ж<IngressStatus> DeepCopy⁔(/*this*/ ж<IngressStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<IngressTLS> Ꮡin, ж<IngressTLS> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Hosts != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑHosts, Ꮡout.ᏑHosts);
        outΔ1.ValueSlot = new slice<@string>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    return;
}

internal static ж<IngressTLS> DeepCopy⁔(/*this*/ ж<IngressTLS> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<IngressTLS>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicy> Ꮡin, ж<NetworkPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<NetworkPolicy> DeepCopy⁔(/*this*/ ж<NetworkPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NetworkPolicy> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NetworkPolicyжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡin, ж<NetworkPolicyEgressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<NetworkPolicyPort>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.To != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTo, Ꮡout.ᏑTo);
        outΔ2.ValueSlot = new slice<NetworkPolicyPeer>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyEgressRule> DeepCopy⁔(/*this*/ ж<NetworkPolicyEgressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyEgressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡin, ж<NetworkPolicyIngressRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Ports != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPorts, Ꮡout.ᏑPorts);
        outΔ1.ValueSlot = new slice<NetworkPolicyPort>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.From != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFrom, Ꮡout.ᏑFrom);
        outΔ2.ValueSlot = new slice<NetworkPolicyPeer>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyIngressRule> DeepCopy⁔(/*this*/ ж<NetworkPolicyIngressRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyIngressRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyList> Ꮡin, ж<NetworkPolicyList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<NetworkPolicy>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<NetworkPolicyList> DeepCopy⁔(/*this*/ ж<NetworkPolicyList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<NetworkPolicyList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new NetworkPolicyListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡin, ж<NetworkPolicyPeer> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.PodSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑPodSelector, Ꮡout.ᏑPodSelector);
        outΔ1.ValueSlot = @new<v1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.NamespaceSelector != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑNamespaceSelector, Ꮡout.ᏑNamespaceSelector);
        outΔ2.ValueSlot = @new<v1.LabelSelector>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.IPBlock != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑIPBlock, Ꮡout.ᏑIPBlock);
        outΔ3.ValueSlot = @new<IPBlock>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<NetworkPolicyPeer> DeepCopy⁔(/*this*/ ж<NetworkPolicyPeer> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyPeer>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicyPort> Ꮡin, ж<NetworkPolicyPort> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Protocol != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑProtocol, Ꮡout.ᏑProtocol);
        outΔ1.ValueSlot = @new<corev1.Protocol>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Port != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPort, Ꮡout.ᏑPort);
        outΔ2.ValueSlot = @new<intstr.IntOrString>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.EndPort != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑEndPort, Ꮡout.ᏑEndPort);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<NetworkPolicyPort> DeepCopy⁔(/*this*/ ж<NetworkPolicyPort> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicyPort>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<NetworkPolicySpec> Ꮡin, ж<NetworkPolicySpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑPodSelector.DeepCopyInto(Ꮡout.ᏑPodSelector);
    if (@in.Ingress != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑIngress, Ꮡout.ᏑIngress);
        outΔ1.ValueSlot = new slice<NetworkPolicyIngressRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.Egress != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑEgress, Ꮡout.ᏑEgress);
        outΔ2.ValueSlot = new slice<NetworkPolicyEgressRule>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.PolicyTypes != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPolicyTypes, Ꮡout.ᏑPolicyTypes);
        outΔ3.ValueSlot = new slice<PolicyType>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    return;
}

internal static ж<NetworkPolicySpec> DeepCopy⁔(/*this*/ ж<NetworkPolicySpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<NetworkPolicySpec>();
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

internal static void DeepCopyInto⁔(/*this*/ ref RollbackConfig @in, ж<RollbackConfig> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<RollbackConfig> DeepCopy⁔(/*this*/ ж<RollbackConfig> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<RollbackConfig>();
    @in.DeepCopyInto(@out);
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

} // end v1beta1_package
