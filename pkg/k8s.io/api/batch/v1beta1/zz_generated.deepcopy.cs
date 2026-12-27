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

using v1 = global::go.k8s.io.api.core.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.api.batch;
using global::go.k8s.io.apimachinery.pkg.apis.meta;

partial class v1beta1_package {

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
        outΔ1.ValueSlot = new slice<v1.ObjectReference>(len(inΔ1.ValueSlot));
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

} // end v1beta1_package
