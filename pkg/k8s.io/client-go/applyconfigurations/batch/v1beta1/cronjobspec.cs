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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using batchv1beta1 = global::go.k8s.io.api.batch.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.batch.v1beta1_package;

partial class v1beta1_package {

partial struct CronJobSpecApplyConfiguration {
    public ж<@string> Schedule; /*`json:"schedule,omitempty"`*/
    public ж<@string> TimeZone; /*`json:"timeZone,omitempty"`*/
    public ж<int64> StartingDeadlineSeconds; /*`json:"startingDeadlineSeconds,omitempty"`*/
    public ж<batchv1beta1.ConcurrencyPolicy> ConcurrencyPolicy; /*`json:"concurrencyPolicy,omitempty"`*/
    public ж<bool> Suspend; /*`json:"suspend,omitempty"`*/
    public ж<JobTemplateSpecApplyConfiguration> JobTemplate; /*`json:"jobTemplate,omitempty"`*/
    public ж<int32> SuccessfulJobsHistoryLimit; /*`json:"successfulJobsHistoryLimit,omitempty"`*/
    public ж<int32> FailedJobsHistoryLimit; /*`json:"failedJobsHistoryLimit,omitempty"`*/
}

public static ж<CronJobSpecApplyConfiguration> CronJobSpec() {
    return Ꮡ(new CronJobSpecApplyConfiguration());
}

internal static ж<CronJobSpecApplyConfiguration> WithSchedule⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Schedule = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithTimeZone⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TimeZone = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithStartingDeadlineSeconds⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartingDeadlineSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithConcurrencyPolicy⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, batchv1beta1.ConcurrencyPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ConcurrencyPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithSuspend⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Suspend = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithJobTemplate⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, ж<JobTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.JobTemplate = value;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithSuccessfulJobsHistoryLimit⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SuccessfulJobsHistoryLimit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CronJobSpecApplyConfiguration> WithFailedJobsHistoryLimit⁔(/*this*/ ж<CronJobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FailedJobsHistoryLimit = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
