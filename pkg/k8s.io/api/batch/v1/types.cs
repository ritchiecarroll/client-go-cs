/*
Copyright 2016 The Kubernetes Authors.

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
using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using global::go.k8s.io.apimachinery.pkg;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;

partial class v1_package {

internal static readonly @string labelPrefix = "batch.kubernetes.io/"u8;
public static readonly @string CronJobScheduledTimestampAnnotation = "batch.kubernetes.io/cronjob-scheduled-timestamp";
public static readonly @string JobCompletionIndexAnnotation = "batch.kubernetes.io/job-completion-index";
public static readonly @string JobTrackingFinalizer = "batch.kubernetes.io/job-tracking";
public static readonly @string JobNameLabel = "batch.kubernetes.io/job-name";
public static readonly @string ControllerUidLabel = "batch.kubernetes.io/controller-uid";
public static readonly @string JobIndexFailureCountAnnotation = "batch.kubernetes.io/job-index-failure-count";
public static readonly @string JobIndexIgnoredFailureCountAnnotation = "batch.kubernetes.io/job-index-ignored-failure-count";
public static readonly @string JobControllerName = "kubernetes.io/job-controller"u8;

partial struct Job {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public JobSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public JobStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct JobList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Job> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct CompletionMode /*@string*/;

public static readonly CompletionMode NonIndexedCompletion = "NonIndexed"u8;
public static readonly CompletionMode IndexedCompletion = "Indexed"u8;

partial struct PodFailurePolicyAction /*@string*/;

public static readonly PodFailurePolicyAction PodFailurePolicyActionFailJob = "FailJob"u8;
public static readonly PodFailurePolicyAction PodFailurePolicyActionFailIndex = "FailIndex"u8;
public static readonly PodFailurePolicyAction PodFailurePolicyActionIgnore = "Ignore"u8;
public static readonly PodFailurePolicyAction PodFailurePolicyActionCount = "Count"u8;

partial struct PodFailurePolicyOnExitCodesOperator /*@string*/;

public static readonly PodFailurePolicyOnExitCodesOperator PodFailurePolicyOnExitCodesOpIn = "In"u8;
public static readonly PodFailurePolicyOnExitCodesOperator PodFailurePolicyOnExitCodesOpNotIn = "NotIn"u8;

partial struct PodReplacementPolicy /*@string*/;

public static readonly PodReplacementPolicy TerminatingOrFailed = "TerminatingOrFailed"u8;
public static readonly PodReplacementPolicy Failed = "Failed"u8;

partial struct PodFailurePolicyOnExitCodesRequirement {
    public ж<@string> ContainerName; /*`json:"containerName,omitempty" protobuf:"bytes,1,opt,name=containerName"`*/
    public PodFailurePolicyOnExitCodesOperator Operator; /*`json:"operator" protobuf:"bytes,2,req,name=operator"`*/
    public slice<int32> Values; /*`json:"values" protobuf:"varint,3,rep,name=values"`*/
}

partial struct PodFailurePolicyOnPodConditionsPattern {
    public corev1.PodConditionType Type; /*`json:"type" protobuf:"bytes,1,req,name=type"`*/
    public corev1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,req,name=status"`*/
}

partial struct PodFailurePolicyRule {
    public PodFailurePolicyAction Action; /*`json:"action" protobuf:"bytes,1,req,name=action"`*/
    public ж<PodFailurePolicyOnExitCodesRequirement> OnExitCodes; /*`json:"onExitCodes,omitempty" protobuf:"bytes,2,opt,name=onExitCodes"`*/
    public slice<PodFailurePolicyOnPodConditionsPattern> OnPodConditions; /*`json:"onPodConditions,omitempty" protobuf:"bytes,3,opt,name=onPodConditions"`*/
}

partial struct PodFailurePolicy {
    public slice<PodFailurePolicyRule> Rules; /*`json:"rules" protobuf:"bytes,1,opt,name=rules"`*/
}

partial struct SuccessPolicy {
    public slice<SuccessPolicyRule> Rules; /*`json:"rules" protobuf:"bytes,1,opt,name=rules"`*/
}

partial struct SuccessPolicyRule {
    public ж<@string> SucceededIndexes; /*`json:"succeededIndexes,omitempty" protobuf:"bytes,1,opt,name=succeededIndexes"`*/
    public ж<int32> SucceededCount; /*`json:"succeededCount,omitempty" protobuf:"varint,2,opt,name=succeededCount"`*/
}

partial struct JobSpec {
    public ж<int32> Parallelism; /*`json:"parallelism,omitempty" protobuf:"varint,1,opt,name=parallelism"`*/
    public ж<int32> Completions; /*`json:"completions,omitempty" protobuf:"varint,2,opt,name=completions"`*/
    public ж<int64> ActiveDeadlineSeconds; /*`json:"activeDeadlineSeconds,omitempty" protobuf:"varint,3,opt,name=activeDeadlineSeconds"`*/
    public ж<PodFailurePolicy> PodFailurePolicy; /*`json:"podFailurePolicy,omitempty" protobuf:"bytes,11,opt,name=podFailurePolicy"`*/
    public ж<SuccessPolicy> SuccessPolicy; /*`json:"successPolicy,omitempty" protobuf:"bytes,16,opt,name=successPolicy"`*/
    public ж<int32> BackoffLimit; /*`json:"backoffLimit,omitempty" protobuf:"varint,7,opt,name=backoffLimit"`*/
    public ж<int32> BackoffLimitPerIndex; /*`json:"backoffLimitPerIndex,omitempty" protobuf:"varint,12,opt,name=backoffLimitPerIndex"`*/
    public ж<int32> MaxFailedIndexes; /*`json:"maxFailedIndexes,omitempty" protobuf:"varint,13,opt,name=maxFailedIndexes"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,4,opt,name=selector"`*/
    public ж<bool> ManualSelector; /*`json:"manualSelector,omitempty" protobuf:"varint,5,opt,name=manualSelector"`*/
    public corev1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,6,opt,name=template"`*/
    public ж<int32> TTLSecondsAfterFinished; /*`json:"ttlSecondsAfterFinished,omitempty" protobuf:"varint,8,opt,name=ttlSecondsAfterFinished"`*/
    public ж<CompletionMode> CompletionMode; /*`json:"completionMode,omitempty" protobuf:"bytes,9,opt,name=completionMode,casttype=CompletionMode"`*/
    public ж<bool> Suspend; /*`json:"suspend,omitempty" protobuf:"varint,10,opt,name=suspend"`*/
    public ж<PodReplacementPolicy> PodReplacementPolicy; /*`json:"podReplacementPolicy,omitempty" protobuf:"bytes,14,opt,name=podReplacementPolicy,casttype=podReplacementPolicy"`*/
    public ж<@string> ManagedBy; /*`json:"managedBy,omitempty" protobuf:"bytes,15,opt,name=managedBy"`*/
    public ж<JobSchedulingConfiguration> Scheduling; /*`json:"scheduling,omitempty" protobuf:"bytes,17,opt,name=scheduling"`*/
}

partial struct JobSchedulingConfiguration {
    public ж<schedulingv1alpha3.WorkloadPodGroupSchedulingPolicy> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty" protobuf:"bytes,1,opt,name=schedulingPolicy"`*/
    public ж<schedulingv1alpha3.WorkloadPodGroupSchedulingConstraints> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty" protobuf:"bytes,2,opt,name=schedulingConstraints"`*/
    public ж<schedulingv1alpha3.WorkloadPodGroupDisruptionMode> DisruptionMode; /*`json:"disruptionMode,omitempty" protobuf:"bytes,3,opt,name=disruptionMode"`*/
    public slice<schedulingv1alpha3.WorkloadPodGroupResourceClaim> ResourceClaims; /*`json:"resourceClaims,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,4,rep,name=resourceClaims"`*/
}

partial struct JobStatus {
    public slice<JobCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty" protobuf:"bytes,2,opt,name=startTime"`*/
    public ж<metav1.Time> CompletionTime; /*`json:"completionTime,omitempty" protobuf:"bytes,3,opt,name=completionTime"`*/
    public int32 Active; /*`json:"active,omitempty" protobuf:"varint,4,opt,name=active"`*/
    public int32 Succeeded; /*`json:"succeeded,omitempty" protobuf:"varint,5,opt,name=succeeded"`*/
    public int32 Failed; /*`json:"failed,omitempty" protobuf:"varint,6,opt,name=failed"`*/
    public ж<int32> Terminating; /*`json:"terminating,omitempty" protobuf:"varint,11,opt,name=terminating"`*/
    public @string CompletedIndexes; /*`json:"completedIndexes,omitempty" protobuf:"bytes,7,opt,name=completedIndexes"`*/
    public ж<@string> FailedIndexes; /*`json:"failedIndexes,omitempty" protobuf:"bytes,10,opt,name=failedIndexes"`*/
    public ж<UncountedTerminatedPods> UncountedTerminatedPods; /*`json:"uncountedTerminatedPods,omitempty" protobuf:"bytes,8,opt,name=uncountedTerminatedPods"`*/
    public ж<int32> Ready; /*`json:"ready,omitempty" protobuf:"varint,9,opt,name=ready"`*/
}

partial struct UncountedTerminatedPods {
    public slice<types.UID> Succeeded; /*`json:"succeeded,omitempty" protobuf:"bytes,1,rep,name=succeeded,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
    public slice<types.UID> Failed; /*`json:"failed,omitempty" protobuf:"bytes,2,rep,name=failed,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
}

partial struct JobConditionType /*@string*/;

public static readonly JobConditionType JobSuspended = "Suspended"u8;
public static readonly JobConditionType JobComplete = "Complete"u8;
public static readonly JobConditionType JobFailed = "Failed"u8;
public static readonly JobConditionType JobFailureTarget = "FailureTarget"u8;
public static readonly JobConditionType JobSuccessCriteriaMet = "SuccessCriteriaMet"u8;

public static readonly @string JobReasonPodFailurePolicy = "PodFailurePolicy"u8;
public static readonly @string JobReasonBackoffLimitExceeded = "BackoffLimitExceeded"u8;
public static readonly @string JobReasonDeadlineExceeded = "DeadlineExceeded"u8;
public static readonly @string JobReasonMaxFailedIndexesExceeded = "MaxFailedIndexesExceeded"u8;
public static readonly @string JobReasonFailedIndexes = "FailedIndexes"u8;
public static readonly @string JobReasonSuccessPolicy = "SuccessPolicy"u8;
public static readonly @string JobReasonCompletionsReached = "CompletionsReached"u8;

partial struct JobCondition {
    public JobConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=JobConditionType"`*/
    public corev1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastProbeTime; /*`json:"lastProbeTime,omitempty" protobuf:"bytes,3,opt,name=lastProbeTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct JobTemplateSpec {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public JobSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct CronJob {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CronJobSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public CronJobStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct CronJobList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<CronJob> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct CronJobSpec {
    public @string Schedule; /*`json:"schedule" protobuf:"bytes,1,opt,name=schedule"`*/
    public ж<@string> TimeZone; /*`json:"timeZone,omitempty" protobuf:"bytes,8,opt,name=timeZone"`*/
    public ж<int64> StartingDeadlineSeconds; /*`json:"startingDeadlineSeconds,omitempty" protobuf:"varint,2,opt,name=startingDeadlineSeconds"`*/
    public ConcurrencyPolicy ConcurrencyPolicy; /*`json:"concurrencyPolicy,omitempty" protobuf:"bytes,3,opt,name=concurrencyPolicy,casttype=ConcurrencyPolicy"`*/
    public ж<bool> Suspend; /*`json:"suspend,omitempty" protobuf:"varint,4,opt,name=suspend"`*/
    public JobTemplateSpec JobTemplate; /*`json:"jobTemplate" protobuf:"bytes,5,opt,name=jobTemplate"`*/
    public ж<int32> SuccessfulJobsHistoryLimit; /*`json:"successfulJobsHistoryLimit,omitempty" protobuf:"varint,6,opt,name=successfulJobsHistoryLimit"`*/
    public ж<int32> FailedJobsHistoryLimit; /*`json:"failedJobsHistoryLimit,omitempty" protobuf:"varint,7,opt,name=failedJobsHistoryLimit"`*/
}

partial struct ConcurrencyPolicy /*@string*/;

public static readonly ConcurrencyPolicy AllowConcurrent = "Allow"u8;
public static readonly ConcurrencyPolicy ForbidConcurrent = "Forbid"u8;
public static readonly ConcurrencyPolicy ReplaceConcurrent = "Replace"u8;

partial struct CronJobStatus {
    public slice<corev1.ObjectReference> Active; /*`json:"active,omitempty" protobuf:"bytes,1,rep,name=active"`*/
    public ж<metav1.Time> LastScheduleTime; /*`json:"lastScheduleTime,omitempty" protobuf:"bytes,4,opt,name=lastScheduleTime"`*/
    public ж<metav1.Time> LastSuccessfulTime; /*`json:"lastSuccessfulTime,omitempty" protobuf:"bytes,5,opt,name=lastSuccessfulTime"`*/
}

} // end v1_package
