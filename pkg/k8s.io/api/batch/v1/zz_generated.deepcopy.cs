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

namespace go.k8s.io.api.batch;

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.api.core;
using global::go.k8s.io.api.scheduling;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<CronJob> Ꮡin, ж<CronJob> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<CronJob> DeepCopy⁔(/*this*/ ж<CronJob> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CronJob>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CronJob> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CronJobжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CronJobList> Ꮡin, ж<CronJobList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<CronJob>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<CronJobList> DeepCopy⁔(/*this*/ ж<CronJobList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CronJobList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<CronJobList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new CronJobListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CronJobSpec> Ꮡin, ж<CronJobSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TimeZone != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTimeZone, Ꮡout.ᏑTimeZone);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.StartingDeadlineSeconds != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑStartingDeadlineSeconds, Ꮡout.ᏑStartingDeadlineSeconds);
        outΔ2.ValueSlot = @new<int64>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Suspend != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑSuspend, Ꮡout.ᏑSuspend);
        outΔ3.ValueSlot = @new<bool>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    Ꮡin.ᏑJobTemplate.DeepCopyInto(Ꮡout.ᏑJobTemplate);
    if (@in.SuccessfulJobsHistoryLimit != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑSuccessfulJobsHistoryLimit, Ꮡout.ᏑSuccessfulJobsHistoryLimit);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.FailedJobsHistoryLimit != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑFailedJobsHistoryLimit, Ꮡout.ᏑFailedJobsHistoryLimit);
        outΔ5.ValueSlot = @new<int32>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    return;
}

internal static ж<CronJobSpec> DeepCopy⁔(/*this*/ ж<CronJobSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CronJobSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<CronJobStatus> Ꮡin, ж<CronJobStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Active != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑActive, Ꮡout.ᏑActive);
        outΔ1.ValueSlot = new slice<corev1.ObjectReference>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.LastScheduleTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLastScheduleTime, Ꮡout.ᏑLastScheduleTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.LastSuccessfulTime != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑLastSuccessfulTime, Ꮡout.ᏑLastSuccessfulTime);
        outΔ3.ValueSlot = (inΔ3.ValueSlot).DeepCopy();
    }
    return;
}

internal static ж<CronJobStatus> DeepCopy⁔(/*this*/ ж<CronJobStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CronJobStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<Job> Ꮡin, ж<Job> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<Job> DeepCopy⁔(/*this*/ ж<Job> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Job>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Job> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new JobжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref JobCondition @in, ж<JobCondition> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastProbeTime.DeepCopyInto(Ꮡout.ᏑLastProbeTime);
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    return;
}

internal static ж<JobCondition> DeepCopy⁔(/*this*/ ж<JobCondition> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobCondition>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<JobList> Ꮡin, ж<JobList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<Job>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<JobList> DeepCopy⁔(/*this*/ ж<JobList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<JobList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new JobListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<JobSchedulingConfiguration> Ꮡin, ж<JobSchedulingConfiguration> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SchedulingPolicy != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSchedulingPolicy, Ꮡout.ᏑSchedulingPolicy);
        outΔ1.ValueSlot = @new<v1alpha3.WorkloadPodGroupSchedulingPolicy>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.SchedulingConstraints != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSchedulingConstraints, Ꮡout.ᏑSchedulingConstraints);
        outΔ2.ValueSlot = @new<v1alpha3.WorkloadPodGroupSchedulingConstraints>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.DisruptionMode != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑDisruptionMode, Ꮡout.ᏑDisruptionMode);
        outΔ3.ValueSlot = @new<v1alpha3.WorkloadPodGroupDisruptionMode>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.ResourceClaims != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑResourceClaims, Ꮡout.ᏑResourceClaims);
        outΔ4.ValueSlot = new slice<v1alpha3.WorkloadPodGroupResourceClaim>(len(inΔ4.ValueSlot));
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    return;
}

internal static ж<JobSchedulingConfiguration> DeepCopy⁔(/*this*/ ж<JobSchedulingConfiguration> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobSchedulingConfiguration>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<JobSpec> Ꮡin, ж<JobSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Parallelism != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑParallelism, Ꮡout.ᏑParallelism);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Completions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCompletions, Ꮡout.ᏑCompletions);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.ActiveDeadlineSeconds != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑActiveDeadlineSeconds, Ꮡout.ᏑActiveDeadlineSeconds);
        outΔ3.ValueSlot = @new<int64>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    if (@in.PodFailurePolicy != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑPodFailurePolicy, Ꮡout.ᏑPodFailurePolicy);
        outΔ4.ValueSlot = @new<PodFailurePolicy>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.SuccessPolicy != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑSuccessPolicy, Ꮡout.ᏑSuccessPolicy);
        outΔ5.ValueSlot = @new<SuccessPolicy>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    if (@in.BackoffLimit != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑBackoffLimit, Ꮡout.ᏑBackoffLimit);
        outΔ6.ValueSlot = @new<int32>();
        (outΔ6.ValueSlot).Value = (inΔ6.ValueSlot).Value;
    }
    if (@in.BackoffLimitPerIndex != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑBackoffLimitPerIndex, Ꮡout.ᏑBackoffLimitPerIndex);
        outΔ7.ValueSlot = @new<int32>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    if (@in.MaxFailedIndexes != nil) {
        var (inΔ8, outΔ8) = (Ꮡin.ᏑMaxFailedIndexes, Ꮡout.ᏑMaxFailedIndexes);
        outΔ8.ValueSlot = @new<int32>();
        (outΔ8.ValueSlot).Value = (inΔ8.ValueSlot).Value;
    }
    if (@in.Selector != nil) {
        var (inΔ9, outΔ9) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ9.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ9.ValueSlot).DeepCopyInto(outΔ9.ValueSlot);
    }
    if (@in.ManualSelector != nil) {
        var (inΔ10, outΔ10) = (Ꮡin.ᏑManualSelector, Ꮡout.ᏑManualSelector);
        outΔ10.ValueSlot = @new<bool>();
        (outΔ10.ValueSlot).Value = (inΔ10.ValueSlot).Value;
    }
    Ꮡin.ᏑTemplate.DeepCopyInto(Ꮡout.ᏑTemplate);
    if (@in.TTLSecondsAfterFinished != nil) {
        var (inΔ11, outΔ11) = (Ꮡin.ᏑTTLSecondsAfterFinished, Ꮡout.ᏑTTLSecondsAfterFinished);
        outΔ11.ValueSlot = @new<int32>();
        (outΔ11.ValueSlot).Value = (inΔ11.ValueSlot).Value;
    }
    if (@in.CompletionMode != nil) {
        var (inΔ12, outΔ12) = (Ꮡin.ᏑCompletionMode, Ꮡout.ᏑCompletionMode);
        outΔ12.ValueSlot = @new<CompletionMode>();
        (outΔ12.ValueSlot).Value = (inΔ12.ValueSlot).Value;
    }
    if (@in.Suspend != nil) {
        var (inΔ13, outΔ13) = (Ꮡin.ᏑSuspend, Ꮡout.ᏑSuspend);
        outΔ13.ValueSlot = @new<bool>();
        (outΔ13.ValueSlot).Value = (inΔ13.ValueSlot).Value;
    }
    if (@in.PodReplacementPolicy != nil) {
        var (inΔ14, outΔ14) = (Ꮡin.ᏑPodReplacementPolicy, Ꮡout.ᏑPodReplacementPolicy);
        outΔ14.ValueSlot = @new<PodReplacementPolicy>();
        (outΔ14.ValueSlot).Value = (inΔ14.ValueSlot).Value;
    }
    if (@in.ManagedBy != nil) {
        var (inΔ15, outΔ15) = (Ꮡin.ᏑManagedBy, Ꮡout.ᏑManagedBy);
        outΔ15.ValueSlot = @new<@string>();
        (outΔ15.ValueSlot).Value = (inΔ15.ValueSlot).Value;
    }
    if (@in.Scheduling != nil) {
        var (inΔ16, outΔ16) = (Ꮡin.ᏑScheduling, Ꮡout.ᏑScheduling);
        outΔ16.ValueSlot = @new<JobSchedulingConfiguration>();
        (inΔ16.ValueSlot).DeepCopyInto(outΔ16.ValueSlot);
    }
    return;
}

internal static ж<JobSpec> DeepCopy⁔(/*this*/ ж<JobSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<JobStatus> Ꮡin, ж<JobStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Conditions != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ1.ValueSlot = new slice<JobCondition>(len(inΔ1.ValueSlot), () => new());
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            (inΔ1.ValueSlot)[i].DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    if (@in.StartTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑStartTime, Ꮡout.ᏑStartTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.CompletionTime != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCompletionTime, Ꮡout.ᏑCompletionTime);
        outΔ3.ValueSlot = (inΔ3.ValueSlot).DeepCopy();
    }
    if (@in.Terminating != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑTerminating, Ꮡout.ᏑTerminating);
        outΔ4.ValueSlot = @new<int32>();
        (outΔ4.ValueSlot).Value = (inΔ4.ValueSlot).Value;
    }
    if (@in.FailedIndexes != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑFailedIndexes, Ꮡout.ᏑFailedIndexes);
        outΔ5.ValueSlot = @new<@string>();
        (outΔ5.ValueSlot).Value = (inΔ5.ValueSlot).Value;
    }
    if (@in.UncountedTerminatedPods != nil) {
        var (inΔ6, outΔ6) = (Ꮡin.ᏑUncountedTerminatedPods, Ꮡout.ᏑUncountedTerminatedPods);
        outΔ6.ValueSlot = @new<UncountedTerminatedPods>();
        (inΔ6.ValueSlot).DeepCopyInto(outΔ6.ValueSlot);
    }
    if (@in.Ready != nil) {
        var (inΔ7, outΔ7) = (Ꮡin.ᏑReady, Ꮡout.ᏑReady);
        outΔ7.ValueSlot = @new<int32>();
        (outΔ7.ValueSlot).Value = (inΔ7.ValueSlot).Value;
    }
    return;
}

internal static ж<JobStatus> DeepCopy⁔(/*this*/ ж<JobStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<JobTemplateSpec> Ꮡin, ж<JobTemplateSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    return;
}

internal static ж<JobTemplateSpec> DeepCopy⁔(/*this*/ ж<JobTemplateSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<JobTemplateSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodFailurePolicy> Ꮡin, ж<PodFailurePolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<PodFailurePolicyRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<PodFailurePolicy> DeepCopy⁔(/*this*/ ж<PodFailurePolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodFailurePolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodFailurePolicyOnExitCodesRequirement> Ꮡin, ж<PodFailurePolicyOnExitCodesRequirement> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ContainerName != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑContainerName, Ꮡout.ᏑContainerName);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Values != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑValues, Ꮡout.ᏑValues);
        outΔ2.ValueSlot = new slice<int32>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<PodFailurePolicyOnExitCodesRequirement> DeepCopy⁔(/*this*/ ж<PodFailurePolicyOnExitCodesRequirement> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodFailurePolicyOnExitCodesRequirement>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref PodFailurePolicyOnPodConditionsPattern @in, ж<PodFailurePolicyOnPodConditionsPattern> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<PodFailurePolicyOnPodConditionsPattern> DeepCopy⁔(/*this*/ ж<PodFailurePolicyOnPodConditionsPattern> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodFailurePolicyOnPodConditionsPattern>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodFailurePolicyRule> Ꮡin, ж<PodFailurePolicyRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.OnExitCodes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑOnExitCodes, Ꮡout.ᏑOnExitCodes);
        outΔ1.ValueSlot = @new<PodFailurePolicyOnExitCodesRequirement>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.OnPodConditions != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑOnPodConditions, Ꮡout.ᏑOnPodConditions);
        outΔ2.ValueSlot = new slice<PodFailurePolicyOnPodConditionsPattern>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<PodFailurePolicyRule> DeepCopy⁔(/*this*/ ж<PodFailurePolicyRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodFailurePolicyRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SuccessPolicy> Ꮡin, ж<SuccessPolicy> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Rules != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑRules, Ꮡout.ᏑRules);
        outΔ1.ValueSlot = new slice<SuccessPolicyRule>(len(inΔ1.ValueSlot));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<SuccessPolicy> DeepCopy⁔(/*this*/ ж<SuccessPolicy> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SuccessPolicy>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<SuccessPolicyRule> Ꮡin, ж<SuccessPolicyRule> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.SucceededIndexes != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSucceededIndexes, Ꮡout.ᏑSucceededIndexes);
        outΔ1.ValueSlot = @new<@string>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SucceededCount != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSucceededCount, Ꮡout.ᏑSucceededCount);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    return;
}

internal static ж<SuccessPolicyRule> DeepCopy⁔(/*this*/ ж<SuccessPolicyRule> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<SuccessPolicyRule>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<UncountedTerminatedPods> Ꮡin, ж<UncountedTerminatedPods> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Succeeded != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSucceeded, Ꮡout.ᏑSucceeded);
        outΔ1.ValueSlot = new slice<types.UID>(len(inΔ1.ValueSlot));
        copy(outΔ1.ValueSlot, inΔ1.ValueSlot);
    }
    if (@in.Failed != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑFailed, Ꮡout.ᏑFailed);
        outΔ2.ValueSlot = new slice<types.UID>(len(inΔ2.ValueSlot));
        copy(outΔ2.ValueSlot, inΔ2.ValueSlot);
    }
    return;
}

internal static ж<UncountedTerminatedPods> DeepCopy⁔(/*this*/ ж<UncountedTerminatedPods> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<UncountedTerminatedPods>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
