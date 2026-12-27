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

using batchv1 = global::go.k8s.io.api.batch.v1_package;
using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1_package {

partial struct JobSpecApplyConfiguration {
    public ж<int32> Parallelism; /*`json:"parallelism,omitempty"`*/
    public ж<int32> Completions; /*`json:"completions,omitempty"`*/
    public ж<int64> ActiveDeadlineSeconds; /*`json:"activeDeadlineSeconds,omitempty"`*/
    public ж<PodFailurePolicyApplyConfiguration> PodFailurePolicy; /*`json:"podFailurePolicy,omitempty"`*/
    public ж<SuccessPolicyApplyConfiguration> SuccessPolicy; /*`json:"successPolicy,omitempty"`*/
    public ж<int32> BackoffLimit; /*`json:"backoffLimit,omitempty"`*/
    public ж<int32> BackoffLimitPerIndex; /*`json:"backoffLimitPerIndex,omitempty"`*/
    public ж<int32> MaxFailedIndexes; /*`json:"maxFailedIndexes,omitempty"`*/
    public ж<metav1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<bool> ManualSelector; /*`json:"manualSelector,omitempty"`*/
    public ж<corev1.PodTemplateSpecApplyConfiguration> Template; /*`json:"template,omitempty"`*/
    public ж<int32> TTLSecondsAfterFinished; /*`json:"ttlSecondsAfterFinished,omitempty"`*/
    public ж<batchv1.CompletionMode> CompletionMode; /*`json:"completionMode,omitempty"`*/
    public ж<bool> Suspend; /*`json:"suspend,omitempty"`*/
    public ж<batchv1.PodReplacementPolicy> PodReplacementPolicy; /*`json:"podReplacementPolicy,omitempty"`*/
    public ж<@string> ManagedBy; /*`json:"managedBy,omitempty"`*/
    public ж<JobSchedulingConfigurationApplyConfiguration> Scheduling; /*`json:"scheduling,omitempty"`*/
}

public static ж<JobSpecApplyConfiguration> JobSpec() {
    return Ꮡ(new JobSpecApplyConfiguration());
}

internal static ж<JobSpecApplyConfiguration> WithParallelism⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Parallelism = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithCompletions⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Completions = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithActiveDeadlineSeconds⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ActiveDeadlineSeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithPodFailurePolicy⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, ж<PodFailurePolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.PodFailurePolicy = value;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithSuccessPolicy⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, ж<SuccessPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SuccessPolicy = value;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithBackoffLimit⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BackoffLimit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithBackoffLimitPerIndex⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.BackoffLimitPerIndex = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithMaxFailedIndexes⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxFailedIndexes = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, ж<metav1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithManualSelector⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ManualSelector = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithTemplate⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Template = value;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithTTLSecondsAfterFinished⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TTLSecondsAfterFinished = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithCompletionMode⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, batchv1.CompletionMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CompletionMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithSuspend⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Suspend = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithPodReplacementPolicy⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, batchv1.PodReplacementPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PodReplacementPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithManagedBy⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ManagedBy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<JobSpecApplyConfiguration> WithScheduling⁔(/*this*/ ж<JobSpecApplyConfiguration> Ꮡb, ж<JobSchedulingConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Scheduling = value;
    return Ꮡb;
}

} // end v1_package
