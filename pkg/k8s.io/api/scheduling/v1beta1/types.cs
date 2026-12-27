/*
Copyright 2018 The Kubernetes Authors.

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

namespace go.k8s.io.api.scheduling;

using apiv1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta1_package {

partial struct PriorityClass {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public int32 Value; /*`json:"value" protobuf:"bytes,2,opt,name=value"`*/
    public bool GlobalDefault; /*`json:"globalDefault,omitempty" protobuf:"bytes,3,opt,name=globalDefault"`*/
    public @string Description; /*`json:"description,omitempty" protobuf:"bytes,4,opt,name=description"`*/
    public ж<apiv1.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,5,opt,name=preemptionPolicy"`*/
}

partial struct PriorityClassList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PriorityClass> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Workload {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public WorkloadSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
}

partial struct WorkloadList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Workload> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

public static UntypedInt WorkloadMaxPodGroupTemplates => 8;
public static UntypedInt WorkloadMaxTreeDepth => 4;

partial struct WorkloadSpec {
    public ж<TypedLocalObjectReference> ControllerRef; /*`json:"controllerRef,omitempty" protobuf:"bytes,1,opt,name=controllerRef"`*/
    public slice<PodGroupTemplate> PodGroupTemplates; /*`json:"podGroupTemplates" protobuf:"bytes,2,rep,name=podGroupTemplates"`*/
    public slice<CompositePodGroupTemplate> CompositePodGroupTemplates; /*`json:"compositePodGroupTemplates,omitempty" protobuf:"bytes,3,rep,name=compositePodGroupTemplates"`*/
}

partial struct TypedLocalObjectReference {
    public @string APIGroup; /*`json:"apiGroup,omitempty" protobuf:"bytes,1,opt,name=apiGroup"`*/
    public @string Kind; /*`json:"kind" protobuf:"bytes,2,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,3,opt,name=name"`*/
}

public static UntypedInt MaxPodGroupResourceClaims => 4;

partial struct PodGroupTemplate {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public PodGroupSchedulingPolicy SchedulingPolicy; /*`json:"schedulingPolicy" protobuf:"bytes,2,opt,name=schedulingPolicy"`*/
    public ж<PodGroupSchedulingConstraints> SchedulingConstraints; /*`json:"schedulingConstraints" protobuf:"bytes,3,opt,name=schedulingConstraints"`*/
    public slice<PodGroupResourceClaim> ResourceClaims; /*`json:"resourceClaims,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,4,rep,name=resourceClaims"`*/
    public ж<DisruptionMode> DisruptionMode; /*`json:"disruptionMode,omitempty" protobuf:"bytes,5,opt,name=disruptionMode"`*/
    public @string PriorityClassName; /*`json:"priorityClassName,omitempty" protobuf:"bytes,6,opt,name=priorityClassName"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty" protobuf:"varint,7,opt,name=priority"`*/
    public ж<PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,8,opt,name=preemptionPolicy"`*/
}

partial struct CompositePodGroupTemplate {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public CompositePodGroupSchedulingPolicy SchedulingPolicy; /*`json:"schedulingPolicy" protobuf:"bytes,2,opt,name=schedulingPolicy"`*/
    public ж<CompositePodGroupSchedulingConstraints> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty" protobuf:"bytes,3,opt,name=schedulingConstraints"`*/
    public ж<CompositeDisruptionMode> DisruptionMode; /*`json:"disruptionMode,omitempty" protobuf:"bytes,4,opt,name=disruptionMode"`*/
    public @string PriorityClassName; /*`json:"priorityClassName,omitempty" protobuf:"bytes,5,opt,name=priorityClassName"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty" protobuf:"varint,6,opt,name=priority"`*/
    public ж<PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,7,opt,name=preemptionPolicy"`*/
    public slice<PodGroupTemplate> PodGroupTemplates; /*`json:"podGroupTemplates,omitempty" protobuf:"bytes,8,rep,name=podGroupTemplates"`*/
    public slice<CompositePodGroupTemplate> CompositePodGroupTemplates; /*`json:"compositePodGroupTemplates,omitempty" protobuf:"bytes,9,rep,name=compositePodGroupTemplates"`*/
}

partial struct PodGroupSchedulingPolicy {
    public ж<BasicSchedulingPolicy> Basic; /*`json:"basic,omitempty" protobuf:"bytes,1,opt,name=basic"`*/
    public ж<GangSchedulingPolicy> Gang; /*`json:"gang,omitempty" protobuf:"bytes,2,opt,name=gang"`*/
}

partial struct BasicSchedulingPolicy {
}

partial struct GangSchedulingPolicy {
    public int32 MinCount; /*`json:"minCount" protobuf:"varint,1,opt,name=minCount"`*/
}

partial struct PodGroupResourceClaim {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty" protobuf:"bytes,2,opt,name=resourceClaimName"`*/
    public ж<@string> ResourceClaimTemplateName; /*`json:"resourceClaimTemplateName,omitempty" protobuf:"bytes,3,opt,name=resourceClaimTemplateName"`*/
}

partial struct DisruptionMode {
    public ж<SingleDisruptionMode> Single; /*`json:"single,omitempty" protobuf:"bytes,1,opt,name=single"`*/
    public ж<AllDisruptionMode> All; /*`json:"all,omitempty" protobuf:"bytes,2,opt,name=all"`*/
}

partial struct SingleDisruptionMode {
}

partial struct AllDisruptionMode {
}

partial struct PreemptionPolicy /*@string*/;

public static readonly PreemptionPolicy PreemptLowerPriority = "PreemptLowerPriority"u8;
public static readonly PreemptionPolicy PreemptNever = "Never"u8;

partial struct PodGroup {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodGroupSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public PodGroupStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PodGroupList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PodGroup> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PodGroupSpec {
    public ж<@string> ParentCompositePodGroupName; /*`json:"parentCompositePodGroupName,omitempty" protobuf:"bytes,1,opt,name=parentCompositePodGroupName"`*/
    public ж<WorkloadReference> WorkloadRef; /*`json:"workloadRef,omitempty" protobuf:"bytes,2,opt,name=workloadRef"`*/
    public PodGroupSchedulingPolicy SchedulingPolicy; /*`json:"schedulingPolicy" protobuf:"bytes,3,opt,name=schedulingPolicy"`*/
    public ж<PodGroupSchedulingConstraints> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty" protobuf:"bytes,4,opt,name=schedulingConstraints"`*/
    public slice<PodGroupResourceClaim> ResourceClaims; /*`json:"resourceClaims,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,5,rep,name=resourceClaims"`*/
    public ж<DisruptionMode> DisruptionMode; /*`json:"disruptionMode,omitempty" protobuf:"bytes,6,opt,name=disruptionMode"`*/
    public @string PriorityClassName; /*`json:"priorityClassName,omitempty" protobuf:"bytes,7,opt,name=priorityClassName"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty" protobuf:"varint,8,opt,name=priority"`*/
    public ж<PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty" protobuf:"bytes,9,opt,name=preemptionPolicy"`*/
}

partial struct PodGroupStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public slice<PodGroupResourceClaimStatus> ResourceClaimStatuses; /*`json:"resourceClaimStatuses,omitempty" patchStrategy:"merge,retainKeys" patchMergeKey:"name" protobuf:"bytes,2,rep,name=resourceClaimStatuses"`*/
}

public static readonly @string PodGroupInitiallyScheduled = "PodGroupInitiallyScheduled"u8;
public static readonly @string DisruptionTarget = "DisruptionTarget"u8;

public static readonly @string PodGroupReasonUnschedulable = "Unschedulable"u8;
public static readonly @string PodGroupReasonSchedulerError = "SchedulerError"u8;
public static readonly @string PodGroupReasonPreemptionByScheduler = "PreemptionByScheduler"u8;

partial struct PodGroupResourceClaimStatus {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty" protobuf:"bytes,2,opt,name=resourceClaimName"`*/
}

partial struct WorkloadReference {
    public @string WorkloadName; /*`json:"workloadName" protobuf:"bytes,1,opt,name=workloadName"`*/
    public @string TemplateName; /*`json:"templateName" protobuf:"bytes,2,opt,name=templateName"`*/
}

partial struct PodGroupSchedulingConstraints {
    public slice<TopologyConstraint> Topology; /*`json:"topology,omitempty" protobuf:"bytes,1,rep,name=topology"`*/
}

partial struct TopologyConstraint {
    public @string Key; /*`json:"key" protobuf:"bytes,1,opt,name=key"`*/
}

partial struct CompositePodGroupSchedulingPolicy {
    public ж<CompositeBasicSchedulingPolicy> Basic; /*`json:"basic,omitempty" protobuf:"bytes,1,opt,name=basic"`*/
    public ж<CompositeGangSchedulingPolicy> Gang; /*`json:"gang,omitempty" protobuf:"bytes,2,opt,name=gang"`*/
}

partial struct CompositeBasicSchedulingPolicy {
}

partial struct CompositeGangSchedulingPolicy {
    public int32 MinGroupCount; /*`json:"minGroupCount" protobuf:"varint,1,req,name=minGroupCount"`*/
}

partial struct CompositeDisruptionMode {
    public ж<SingleCompositeDisruptionMode> Single; /*`json:"single,omitempty" protobuf:"bytes,1,opt,name=single"`*/
    public ж<AllCompositeDisruptionMode> All; /*`json:"all,omitempty" protobuf:"bytes,2,opt,name=all"`*/
}

partial struct SingleCompositeDisruptionMode {
}

partial struct AllCompositeDisruptionMode {
}

partial struct CompositePodGroupSchedulingConstraints {
    public slice<TopologyConstraint> Topology; /*`json:"topology,omitempty" protobuf:"bytes,1,rep,name=topology"`*/
}

} // end v1beta1_package
