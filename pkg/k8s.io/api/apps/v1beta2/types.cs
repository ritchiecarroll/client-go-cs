/*
Copyright 2017 The Kubernetes Authors.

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

using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg;
using global::go.k8s.io.apimachinery.pkg.util;

partial class v1beta2_package {

public static readonly @string ControllerRevisionHashLabelKey = "controller-revision-hash"u8;
public static readonly @string StatefulSetRevisionLabel = "controller-revision-hash";
public static readonly @string DeprecatedRollbackTo = "deprecated.deployment.rollback.to"u8;
public static readonly @string DeprecatedTemplateGeneration = "deprecated.daemonset.template.generation"u8;
public static readonly @string StatefulSetPodNameLabel = "statefulset.kubernetes.io/pod-name"u8;

partial struct ScaleSpec {
    public int32 Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
}

partial struct ScaleStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public map<@string, @string> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,rep,name=selector"`*/
    public @string TargetSelector; /*`json:"targetSelector,omitempty" protobuf:"bytes,3,opt,name=targetSelector"`*/
}

partial struct Scale {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ScaleSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ScaleStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct StatefulSet {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public StatefulSetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public StatefulSetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PodManagementPolicyType /*@string*/;

public static readonly PodManagementPolicyType OrderedReadyPodManagement = "OrderedReady"u8;
public static readonly PodManagementPolicyType ParallelPodManagement = "Parallel"u8;

partial struct StatefulSetUpdateStrategy {
    public StatefulSetUpdateStrategyType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type,casttype=StatefulSetStrategyType"`*/
    public ж<RollingUpdateStatefulSetStrategy> RollingUpdate; /*`json:"rollingUpdate,omitempty" protobuf:"bytes,2,opt,name=rollingUpdate"`*/
}

partial struct StatefulSetUpdateStrategyType /*@string*/;

public static readonly StatefulSetUpdateStrategyType RollingUpdateStatefulSetStrategyType = "RollingUpdate"u8;
public static readonly StatefulSetUpdateStrategyType OnDeleteStatefulSetStrategyType = "OnDelete"u8;

partial struct RollingUpdateStatefulSetStrategy {
    public ж<int32> Partition; /*`json:"partition,omitempty" protobuf:"varint,1,opt,name=partition"`*/
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"varint,2,opt,name=maxUnavailable"`*/
}

partial struct PersistentVolumeClaimRetentionPolicyType /*@string*/;

public static readonly PersistentVolumeClaimRetentionPolicyType RetainPersistentVolumeClaimRetentionPolicyType = "Retain"u8;
public static readonly PersistentVolumeClaimRetentionPolicyType DeletePersistentVolumeClaimRetentionPolicyType = "Delete"u8;

partial struct StatefulSetPersistentVolumeClaimRetentionPolicy {
    public PersistentVolumeClaimRetentionPolicyType WhenDeleted; /*`json:"whenDeleted,omitempty" protobuf:"bytes,1,opt,name=whenDeleted,casttype=PersistentVolumeClaimRetentionPolicyType"`*/
    public PersistentVolumeClaimRetentionPolicyType WhenScaled; /*`json:"whenScaled,omitempty" protobuf:"bytes,2,opt,name=whenScaled,casttype=PersistentVolumeClaimRetentionPolicyType"`*/
}

partial struct StatefulSetOrdinals {
    public int32 Start; /*`json:"start" protobuf:"varint,1,opt,name=start"`*/
}

partial struct StatefulSetSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector" protobuf:"bytes,2,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,3,opt,name=template"`*/
    public slice<v1.PersistentVolumeClaim> VolumeClaimTemplates; /*`json:"volumeClaimTemplates,omitempty" protobuf:"bytes,4,rep,name=volumeClaimTemplates"`*/
    public @string ServiceName; /*`json:"serviceName" protobuf:"bytes,5,opt,name=serviceName"`*/
    public PodManagementPolicyType PodManagementPolicy; /*`json:"podManagementPolicy,omitempty" protobuf:"bytes,6,opt,name=podManagementPolicy,casttype=PodManagementPolicyType"`*/
    public StatefulSetUpdateStrategy UpdateStrategy; /*`json:"updateStrategy,omitempty" protobuf:"bytes,7,opt,name=updateStrategy"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty" protobuf:"varint,8,opt,name=revisionHistoryLimit"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,9,opt,name=minReadySeconds"`*/
    public ж<StatefulSetPersistentVolumeClaimRetentionPolicy> PersistentVolumeClaimRetentionPolicy; /*`json:"persistentVolumeClaimRetentionPolicy,omitempty" protobuf:"bytes,10,opt,name=persistentVolumeClaimRetentionPolicy"`*/
    public ж<StatefulSetOrdinals> Ordinals; /*`json:"ordinals,omitempty" protobuf:"bytes,11,opt,name=ordinals"`*/
}

partial struct StatefulSetStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,2,opt,name=replicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,3,opt,name=readyReplicas"`*/
    public int32 CurrentReplicas; /*`json:"currentReplicas,omitempty" protobuf:"varint,4,opt,name=currentReplicas"`*/
    public int32 UpdatedReplicas; /*`json:"updatedReplicas,omitempty" protobuf:"varint,5,opt,name=updatedReplicas"`*/
    public @string CurrentRevision; /*`json:"currentRevision,omitempty" protobuf:"bytes,6,opt,name=currentRevision"`*/
    public @string UpdateRevision; /*`json:"updateRevision,omitempty" protobuf:"bytes,7,opt,name=updateRevision"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty" protobuf:"varint,9,opt,name=collisionCount"`*/
    public slice<StatefulSetCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,10,rep,name=conditions"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas" protobuf:"varint,11,opt,name=availableReplicas"`*/
}

partial struct StatefulSetConditionType /*@string*/;

partial struct StatefulSetCondition {
    public StatefulSetConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=StatefulSetConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct StatefulSetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<StatefulSet> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Deployment {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DeploymentSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public DeploymentStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct DeploymentSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector" protobuf:"bytes,2,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,3,opt,name=template"`*/
    public DeploymentStrategy Strategy; /*`json:"strategy,omitempty" patchStrategy:"retainKeys" protobuf:"bytes,4,opt,name=strategy"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,5,opt,name=minReadySeconds"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty" protobuf:"varint,6,opt,name=revisionHistoryLimit"`*/
    public bool Paused; /*`json:"paused,omitempty" protobuf:"varint,7,opt,name=paused"`*/
    public ж<int32> ProgressDeadlineSeconds; /*`json:"progressDeadlineSeconds,omitempty" protobuf:"varint,9,opt,name=progressDeadlineSeconds"`*/
}

public static readonly @string DefaultDeploymentUniqueLabelKey = "pod-template-hash"u8;

partial struct DeploymentStrategy {
    public DeploymentStrategyType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type,casttype=DeploymentStrategyType"`*/
    public ж<RollingUpdateDeployment> RollingUpdate; /*`json:"rollingUpdate,omitempty" protobuf:"bytes,2,opt,name=rollingUpdate"`*/
}

partial struct DeploymentStrategyType /*@string*/;

public static readonly DeploymentStrategyType RecreateDeploymentStrategyType = "Recreate"u8;
public static readonly DeploymentStrategyType RollingUpdateDeploymentStrategyType = "RollingUpdate"u8;

partial struct RollingUpdateDeployment {
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"bytes,1,opt,name=maxUnavailable"`*/
    public ж<intstr.IntOrString> MaxSurge; /*`json:"maxSurge,omitempty" protobuf:"bytes,2,opt,name=maxSurge"`*/
}

partial struct DeploymentStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public int32 Replicas; /*`json:"replicas,omitempty" protobuf:"varint,2,opt,name=replicas"`*/
    public int32 UpdatedReplicas; /*`json:"updatedReplicas,omitempty" protobuf:"varint,3,opt,name=updatedReplicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,7,opt,name=readyReplicas"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas,omitempty" protobuf:"varint,4,opt,name=availableReplicas"`*/
    public int32 UnavailableReplicas; /*`json:"unavailableReplicas,omitempty" protobuf:"varint,5,opt,name=unavailableReplicas"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty" protobuf:"varint,9,opt,name=terminatingReplicas"`*/
    public slice<DeploymentCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,6,rep,name=conditions"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty" protobuf:"varint,8,opt,name=collisionCount"`*/
}

partial struct DeploymentConditionType /*@string*/;

public static readonly DeploymentConditionType DeploymentAvailable = "Available"u8;
public static readonly DeploymentConditionType DeploymentProgressing = "Progressing"u8;
public static readonly DeploymentConditionType DeploymentReplicaFailure = "ReplicaFailure"u8;

partial struct DeploymentCondition {
    public DeploymentConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=DeploymentConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastUpdateTime; /*`json:"lastUpdateTime,omitempty" protobuf:"bytes,6,opt,name=lastUpdateTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,7,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct DeploymentList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Deployment> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct DaemonSetUpdateStrategy {
    public DaemonSetUpdateStrategyType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type"`*/
    public ж<RollingUpdateDaemonSet> RollingUpdate; /*`json:"rollingUpdate,omitempty" protobuf:"bytes,2,opt,name=rollingUpdate"`*/
}

partial struct DaemonSetUpdateStrategyType /*@string*/;

public static readonly DaemonSetUpdateStrategyType RollingUpdateDaemonSetStrategyType = "RollingUpdate"u8;
public static readonly DaemonSetUpdateStrategyType OnDeleteDaemonSetStrategyType = "OnDelete"u8;

partial struct RollingUpdateDaemonSet {
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"bytes,1,opt,name=maxUnavailable"`*/
    public ж<intstr.IntOrString> MaxSurge; /*`json:"maxSurge,omitempty" protobuf:"bytes,2,opt,name=maxSurge"`*/
}

partial struct DaemonSetSpec {
    public ж<metav1.LabelSelector> Selector; /*`json:"selector" protobuf:"bytes,1,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template" protobuf:"bytes,2,opt,name=template"`*/
    public DaemonSetUpdateStrategy UpdateStrategy; /*`json:"updateStrategy,omitempty" protobuf:"bytes,3,opt,name=updateStrategy"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,4,opt,name=minReadySeconds"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty" protobuf:"varint,6,opt,name=revisionHistoryLimit"`*/
}

partial struct DaemonSetStatus {
    public int32 CurrentNumberScheduled; /*`json:"currentNumberScheduled" protobuf:"varint,1,opt,name=currentNumberScheduled"`*/
    public int32 NumberMisscheduled; /*`json:"numberMisscheduled" protobuf:"varint,2,opt,name=numberMisscheduled"`*/
    public int32 DesiredNumberScheduled; /*`json:"desiredNumberScheduled" protobuf:"varint,3,opt,name=desiredNumberScheduled"`*/
    public int32 NumberReady; /*`json:"numberReady" protobuf:"varint,4,opt,name=numberReady"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,5,opt,name=observedGeneration"`*/
    public int32 UpdatedNumberScheduled; /*`json:"updatedNumberScheduled,omitempty" protobuf:"varint,6,opt,name=updatedNumberScheduled"`*/
    public int32 NumberAvailable; /*`json:"numberAvailable,omitempty" protobuf:"varint,7,opt,name=numberAvailable"`*/
    public int32 NumberUnavailable; /*`json:"numberUnavailable,omitempty" protobuf:"varint,8,opt,name=numberUnavailable"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty" protobuf:"varint,9,opt,name=collisionCount"`*/
    public slice<DaemonSetCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,10,rep,name=conditions"`*/
}

partial struct DaemonSetConditionType /*@string*/;

partial struct DaemonSetCondition {
    public DaemonSetConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=DaemonSetConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct DaemonSet {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public DaemonSetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public DaemonSetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

public static readonly @string DefaultDaemonSetUniqueLabelKey = "controller-revision-hash";

partial struct DaemonSetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<DaemonSet> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ReplicaSet {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ReplicaSetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ReplicaSetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ReplicaSetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ReplicaSet> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct ReplicaSetSpec {
    public ж<int32> Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 MinReadySeconds; /*`json:"minReadySeconds,omitempty" protobuf:"varint,4,opt,name=minReadySeconds"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector" protobuf:"bytes,2,opt,name=selector"`*/
    public v1.PodTemplateSpec Template; /*`json:"template,omitempty" protobuf:"bytes,3,opt,name=template"`*/
}

partial struct ReplicaSetStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public int32 FullyLabeledReplicas; /*`json:"fullyLabeledReplicas,omitempty" protobuf:"varint,2,opt,name=fullyLabeledReplicas"`*/
    public int32 ReadyReplicas; /*`json:"readyReplicas,omitempty" protobuf:"varint,4,opt,name=readyReplicas"`*/
    public int32 AvailableReplicas; /*`json:"availableReplicas,omitempty" protobuf:"varint,5,opt,name=availableReplicas"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty" protobuf:"varint,7,opt,name=terminatingReplicas"`*/
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,3,opt,name=observedGeneration"`*/
    public slice<ReplicaSetCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,6,rep,name=conditions"`*/
}

partial struct ReplicaSetConditionType /*@string*/;

public static readonly ReplicaSetConditionType ReplicaSetReplicaFailure = "ReplicaFailure"u8;

partial struct ReplicaSetCondition {
    public ReplicaSetConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=ReplicaSetConditionType"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=k8s.io/api/core/v1.ConditionStatus"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct ControllerRevision {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public runtime.RawExtension Data; /*`json:"data" protobuf:"bytes,2,opt,name=data"`*/
    public int64 Revision; /*`json:"revision" protobuf:"varint,3,opt,name=revision"`*/
}

partial struct ControllerRevisionList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<ControllerRevision> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1beta2_package
