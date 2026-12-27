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

namespace go.k8s.io.api.scheduling;

partial class v1alpha3_package {

internal static map<@string, @string> map_AllCompositeDisruptionMode = new map<@string, @string>{
    [""] = "AllCompositeDisruptionMode means that children of a CompositePodGroup can only be disrupted or preempted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AllCompositeDisruptionMode _) {
    return map_AllCompositeDisruptionMode;
}

internal static map<@string, @string> map_AllDisruptionMode = new map<@string, @string>{
    [""] = "AllDisruptionMode specifies that children can only be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ AllDisruptionMode _) {
    return map_AllDisruptionMode;
}

internal static map<@string, @string> map_BasicSchedulingPolicy = new map<@string, @string>{
    [""] = "BasicSchedulingPolicy indicates that standard Kubernetes scheduling behavior should be used."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ BasicSchedulingPolicy _) {
    return map_BasicSchedulingPolicy;
}

internal static map<@string, @string> map_CompositeBasicSchedulingPolicy = new map<@string, @string>{
    [""] = "CompositeBasicSchedulingPolicy indicates that the groups belonging to the composite group should be scheduled independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositeBasicSchedulingPolicy _) {
    return map_CompositeBasicSchedulingPolicy;
}

internal static map<@string, @string> map_CompositeDisruptionMode = new map<@string, @string>{
    [""] = "CompositeDisruptionMode defines how individual entities within a composite pod group can be disrupted. Exactly one mode must be set.",
    ["single"] = "single specifies that children groups can be disrupted independently from each other.",
    ["all"] = "all specifies that all children groups can only be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositeDisruptionMode _) {
    return map_CompositeDisruptionMode;
}

internal static map<@string, @string> map_CompositeGangSchedulingPolicy = new map<@string, @string>{
    [""] = "CompositeGangSchedulingPolicy indicates that the groups belonging to the composite group should be scheduled using all-or-nothing semantics.",
    ["minGroupCount"] = "minGroupCount is the minimum number of child groups that must be schedulable or scheduled at the same time for the scheduler to admit the entire group. It must be a positive integer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositeGangSchedulingPolicy _) {
    return map_CompositeGangSchedulingPolicy;
}

internal static map<@string, @string> map_CompositePodGroup = new map<@string, @string>{
    [""] = "CompositePodGroup represents a runtime instance of pod groups grouped together. CompositePodGroups are created by workload controllers (LWS, JobSet, etc...) from Workload.compositePodGroupTemplates. CompositePodGroup API enablement is toggled by the CompositePodGroup feature gate.",
    ["metadata"] = "metadata is the standard object metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec defines the desired state of the CompositePodGroup.",
    ["status"] = "status represents the current observed state of the CompositePodGroup."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroup _) {
    return map_CompositePodGroup;
}

internal static map<@string, @string> map_CompositePodGroupList = new map<@string, @string>{
    [""] = "CompositePodGroupList contains a list of CompositePodGroup resources.",
    ["metadata"] = "Standard list metadata.",
    ["items"] = "Items is the list of CompositePodGroups."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupList _) {
    return map_CompositePodGroupList;
}

internal static map<@string, @string> map_CompositePodGroupSchedulingConstraints = new map<@string, @string>{
    [""] = "CompositePodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a CompositePodGroup.",
    ["topology"] = "topology defines the topology constraints for the composite pod group. Currently only a single topology constraint can be specified. This may change in the future."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupSchedulingConstraints _) {
    return map_CompositePodGroupSchedulingConstraints;
}

internal static map<@string, @string> map_CompositePodGroupSchedulingPolicy = new map<@string, @string>{
    [""] = "CompositePodGroupSchedulingPolicy defines the scheduling configuration for a CompositePodGroup. Exactly one policy must be set.",
    ["basic"] = "basic specifies that the groups of this composite group should be scheduled independently. This field is immutable.",
    ["gang"] = "gang specifies that the groups of this composite group should be scheduled using all-or-nothing semantics."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupSchedulingPolicy _) {
    return map_CompositePodGroupSchedulingPolicy;
}

[GoLazy] partial class lazyᴛmap_CompositePodGroupSpec { internal static map<@string, @string> map_CompositePodGroupSpec = new map<@string, @string>{
    [""] = "CompositePodGroupSpec defines the desired state of CompositePodGroup.",
    ["parentCompositePodGroupName"] = "parentCompositePodGroupName contains the name of the parent composite pod group within the same namespace as this composite pod group. It must be a DNS name. If it's nil, then this composite pod group is a root of a workload's hierarchy. This field is immutable.",
    ["workloadRef"] = "workloadRef references an optional CompositePodGroup template within the Workload object that was used to create the CompositePodGroup. This field is required. This field is immutable.",
    ["schedulingPolicy"] = "schedulingPolicy defines the scheduling policy for this instance of the CompositePodGroup. Controllers are expected to fill this field by copying it from a CompositePodGroupTemplate. This field is immutable.",
    ["schedulingConstraints"] = "schedulingConstraints defines optional scheduling constraints (e.g. topology) for this CompositePodGroup. Controllers are expected to fill this field by copying it from a CompositePodGroupTemplate. This field is immutable.",
    ["disruptionMode"] = "disruptionMode defines the mode in which a given CompositePodGroup can be disrupted. Controllers are expected to fill this field by copying it from a CompositePodGroupTemplate. One of Single, All. Defaults to Single if unset. This field is immutable.",
    ["priorityClassName"] = "priorityClassName defines the priority that should be considered when scheduling this CompositePodGroup. Controllers are expected to fill this field by copying it from a CompositePodGroupTemplate. If left unspecified, it is validated and resolved similarly to the PriorityClassName field in Pods (i.e. if no priority class is specified, admission control can set this to the global default priority class if it exists. Otherwise, the composite pod group's priority will be zero). This field is immutable.",
    ["priority"] = "priority is the value of priority of this composite pod group. Various system components use this field to find the priority of the composite pod group. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority. This field is immutable.",
    ["preemptionPolicy"] = "preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. Defaults to PreemptLowerPriority if unset. When Priority Admission Controller is enabled, it populates this field from PriorityClassName, and defaults to PreemptLowerPriority if value is unset in PriorityClass. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupSpec _) {
    return map_CompositePodGroupSpec;
}

internal static map<@string, @string> map_CompositePodGroupStatus = new map<@string, @string>{
    [""] = "CompositePodGroupStatus represents information about the status of a composite pod group.",
    ["conditions"] = "conditions represent the latest observations of the CompositePodGroup's state.\n\nKnown condition types: - \"CompositePodGroupInitiallyScheduled\": Indicates whether the overall scheduling requirement\n  for the subtree under this CompositePodGroup has been satisfied. Once this condition\n  transitions to True, it serves as a terminal state and will never revert to False,\n  even if pods are subsequently deleted and group constraints are no longer met.\n- \"DisruptionTarget\": Indicates whether the CompositePodGroup is about to be terminated\n  due to disruption such as preemption.\n\nKnown reasons for the CompositePodGroupInitiallyScheduled condition: - \"Unschedulable\": The CompositePodGroup's subtree could not be placed due to resource constraints,\n  affinity/anti-affinity, or topological constraints.\n- \"SchedulerError\": The CompositePodGroup cannot be scheduled due to some internal error\n  that occurred during scheduling.\n- \"Invalid\": Set to True when kube-scheduler detects an invalid group layout during\n  runtime validation. The `message` field details the specific layout violation (such as\n  a detected cycle, exceeding the maximum depth of 4, or referencing multiple distinct Workloads).\n\nKnown reasons for the DisruptionTarget condition: - \"PreemptionByScheduler\": The CompositePodGroup was targeted by the scheduler's preemption loop\n  to free up capacity for higher-priority preemptors."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupStatus _) {
    return map_CompositePodGroupStatus;
}

[GoLazy] partial class lazyᴛmap_CompositePodGroupTemplate { internal static map<@string, @string> map_CompositePodGroupTemplate = new map<@string, @string>{
    [""] = "CompositePodGroupTemplate represents a template for a CompositePodGroup with a scheduling policy.",
    ["name"] = "name is a unique identifier for the CompositePodGroupTemplate within the Workload. It must be a DNS label. This field is required.",
    ["schedulingPolicy"] = "schedulingPolicy defines the scheduling policy for this template.",
    ["schedulingConstraints"] = "schedulingConstraints defines optional scheduling constraints (e.g. topology) for this CompositePodGroupTemplate. This field is immutable.",
    ["disruptionMode"] = "disruptionMode defines the mode in which a given CompositePodGroup can be disrupted. One of Single, All. This field is immutable.",
    ["priorityClassName"] = "priorityClassName indicates the priority that should be considered when scheduling a composite pod group created from this template. If no priority class is specified, admission control can set this to the global default priority class if it exists. Otherwise, composite pod groups created from this template will have the priority set to zero. This field is immutable.",
    ["priority"] = "priority is the value of priority of composite pod groups created from this template. Various system components use this field to find the priority of the composite pod group. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority. This field is immutable.",
    ["preemptionPolicy"] = "preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled.",
    ["podGroupTemplates"] = "podGroupTemplates is the list of templates for children PodGroups. The maximum number of templates is 8. At least one entry in CompositePodGroupTemplates or PodGroupTemplates must be set.",
    ["compositePodGroupTemplates"] = "compositePodGroupTemplates is the list of templates for children CompositePodGroups. The maximum number of templates is 8. At least one entry in CompositePodGroupTemplates or PodGroupTemplates must be set."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ CompositePodGroupTemplate _) {
    return map_CompositePodGroupTemplate;
}

internal static map<@string, @string> map_DisruptionMode = new map<@string, @string>{
    [""] = "DisruptionMode defines how individual entities within a group can be disrupted. Exactly one mode can be set.",
    ["single"] = "single specifies that children can be disrupted independently from each other.",
    ["all"] = "all specifies that all children can only be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ DisruptionMode _) {
    return map_DisruptionMode;
}

internal static map<@string, @string> map_GangSchedulingPolicy = new map<@string, @string>{
    [""] = "GangSchedulingPolicy defines the parameters for gang scheduling.",
    ["minCount"] = "minCount is the minimum number of pods that must be schedulable or scheduled at the same time for the scheduler to admit the entire group. It must be a positive integer. This field is mutable to support workload scaling.\n\nNote that the scheduler operates on an eventually consistent model. Updates to minCount may not be immediately reflected in scheduling decisions due to propagation delays. If minCount is updated while a scheduling cycle is in progress for that group, the new value may not take effect until the next cycle. Moreover, minCount is only enforced during scheduling, meaning that modifications to this field do not affect already-scheduled pods, applying only to those evaluated in future cycles."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ GangSchedulingPolicy _) {
    return map_GangSchedulingPolicy;
}

internal static map<@string, @string> map_PodGroup = new map<@string, @string>{
    [""] = "PodGroup represents a runtime instance of pods grouped together. PodGroups are created by workload controllers (Job, LWS, JobSet, etc...) from Workload.podGroupTemplates. PodGroup API enablement is toggled by the GenericWorkload feature gate.",
    ["metadata"] = "metadata is the standard object metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec defines the desired state of the PodGroup.",
    ["status"] = "status represents the current observed state of the PodGroup."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroup _) {
    return map_PodGroup;
}

internal static map<@string, @string> map_PodGroupList = new map<@string, @string>{
    [""] = "PodGroupList contains a list of PodGroup resources.",
    ["metadata"] = "Standard list metadata.",
    ["items"] = "Items is the list of PodGroups."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupList _) {
    return map_PodGroupList;
}

internal static map<@string, @string> map_PodGroupResourceClaim = new map<@string, @string>{
    [""] = "PodGroupResourceClaim references exactly one ResourceClaim, either directly or by naming a ResourceClaimTemplate which is then turned into a ResourceClaim for the PodGroup.\n\nIt adds a name to it that uniquely identifies the ResourceClaim inside the PodGroup. Pods that need access to the ResourceClaim define a matching reference in its own Spec.ResourceClaims. The Pod's claim must match all fields of the PodGroup's claim exactly.",
    ["name"] = "name uniquely identifies this resource claim inside the PodGroup. This must be a DNS_LABEL.",
    ["resourceClaimName"] = "resourceClaimName is the name of a ResourceClaim object in the same namespace as this PodGroup. The ResourceClaim will be reserved for the PodGroup instead of its individual pods.\n\nExactly one of ResourceClaimName and ResourceClaimTemplateName must be set.",
    ["resourceClaimTemplateName"] = "resourceClaimTemplateName is the name of a ResourceClaimTemplate object in the same namespace as this PodGroup.\n\nThe template will be used to create a new ResourceClaim, which will be bound to this PodGroup. When this PodGroup is deleted, the ResourceClaim will also be deleted. The PodGroup name and resource name, along with a generated component, will be used to form a unique name for the ResourceClaim, which will be recorded in podgroup.status.resourceClaimStatuses.\n\nThis field is immutable and no changes will be made to the corresponding ResourceClaim by the control plane after creating the ResourceClaim.\n\nExactly one of ResourceClaimName and ResourceClaimTemplateName must be set."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupResourceClaim _) {
    return map_PodGroupResourceClaim;
}

internal static map<@string, @string> map_PodGroupResourceClaimStatus = new map<@string, @string>{
    [""] = "PodGroupResourceClaimStatus is stored in the PodGroupStatus for each PodGroupResourceClaim which references a ResourceClaimTemplate. It stores the generated name for the corresponding ResourceClaim.",
    ["name"] = "name uniquely identifies this resource claim inside the PodGroup. This must match the name of an entry in podgroup.spec.resourceClaims, which implies that the string must be a DNS_LABEL.",
    ["resourceClaimName"] = "resourceClaimName is the name of the ResourceClaim that was generated for the PodGroup in the namespace of the PodGroup. If this is unset, then generating a ResourceClaim was not necessary. The podgroup.spec.resourceClaims entry can be ignored in this case."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupResourceClaimStatus _) {
    return map_PodGroupResourceClaimStatus;
}

internal static map<@string, @string> map_PodGroupSchedulingConstraints = new map<@string, @string>{
    [""] = "PodGroupSchedulingConstraints defines scheduling constraints (e.g. topology) for a PodGroup.",
    ["topology"] = "topology defines the topology constraints for the pod group. Currently only a single topology constraint can be specified. This may change in the future."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupSchedulingConstraints _) {
    return map_PodGroupSchedulingConstraints;
}

internal static map<@string, @string> map_PodGroupSchedulingPolicy = new map<@string, @string>{
    [""] = "PodGroupSchedulingPolicy defines the scheduling configuration for a PodGroup. Exactly one policy must be set. The policy is chosen at creation time by setting either the Basic or Gang field. The PodGroup may not change policy after creation. Fields within chosen policy may be updated after creation when their individual fields allow it.",
    ["basic"] = "basic specifies that the pods in this group should be scheduled using standard Kubernetes scheduling behavior. Setting this field at group creation time opts this group to basic scheduling; this field cannot be changed afterward.",
    ["gang"] = "gang specifies that the pods in this group should be scheduled using all-or-nothing semantics. Setting this field at group creation time opts this group to gang scheduling; this field cannot be set or unset afterward. The minCount field within Gang scheduling policy remains mutable after group creation."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupSchedulingPolicy _) {
    return map_PodGroupSchedulingPolicy;
}

[GoLazy] partial class lazyᴛmap_PodGroupSpec { internal static map<@string, @string> map_PodGroupSpec = new map<@string, @string>{
    [""] = "PodGroupSpec defines the desired state of a PodGroup.",
    ["parentCompositePodGroupName"] = "parentCompositePodGroupName contains the name of the parent composite pod group within the same namespace as this pod group. If it's nil, then this pod group is a root of a workload's hierarchy. This field is used only when the CompositePodGroup feature gate is enabled. This field is immutable.",
    ["workloadRef"] = "workloadRef references an optional PodGroup template within the Workload object that was used to create the PodGroup. This field is immutable.",
    ["schedulingPolicy"] = "schedulingPolicy defines the scheduling policy for this instance of the PodGroup. Controllers are expected to fill this field by copying it from a PodGroupTemplate.",
    ["schedulingConstraints"] = "schedulingConstraints defines optional scheduling constraints (e.g. topology) for this PodGroup. Controllers are expected to fill this field by copying it from a PodGroupTemplate. This field is immutable. This field is only available when the TopologyAwareWorkloadScheduling feature gate is enabled.",
    ["resourceClaims"] = "resourceClaims defines which ResourceClaims may be shared among Pods in the group. Pods consume the devices allocated to a PodGroup's claim by defining a claim in its own Spec.ResourceClaims that matches the PodGroup's claim exactly. The claim must have the same name and refer to the same ResourceClaim or ResourceClaimTemplate.\n\nThis is a beta-level field and requires that the DRAWorkloadResourceClaims feature gate is enabled.\n\nThis field is immutable.",
    ["disruptionMode"] = "disruptionMode defines the mode in which a given PodGroup can be disrupted. Controllers are expected to fill this field by copying it from a PodGroupTemplate. One of Single, All. Defaults to Single if unset. This field is immutable.",
    ["priorityClassName"] = "priorityClassName defines the priority that should be considered when scheduling this pod group. Controllers are expected to fill this field by copying it from a PodGroupTemplate. Otherwise, it is validated and resolved similarly to the PriorityClassName on PodGroupTemplate (i.e. if no priority class is specified, admission control can set this to the global default priority class if it exists. Otherwise, the pod group's priority will be zero). This field is immutable.",
    ["priority"] = "priority is the value of priority of this pod group. Various system components use this field to find the priority of the pod group. When Priority Admission Controller is enabled, it prevents users from setting this field. The admission controller populates this field from PriorityClassName. The higher the value, the higher the priority. This field is immutable.",
    ["preemptionPolicy"] = "preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. Defaults to PreemptLowerPriority if unset. When Priority Admission Controller is enabled, it populates this field from PriorityClassName, and defaults to PreemptLowerPriority if value is unset in PriorityClass. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupSpec _) {
    return map_PodGroupSpec;
}

internal static map<@string, @string> map_PodGroupStatus = new map<@string, @string>{
    [""] = "PodGroupStatus represents information about the status of a pod group.",
    ["conditions"] = "conditions represent the latest observations of the PodGroup's state.\n\nKnown condition types: - \"PodGroupInitiallyScheduled\": Indicates whether the scheduling requirement has been satisfied. Once this condition transitions to True, it serves as a terminal state and will never revert to False, even if pods are subsequently evicted and group constraints are no longer met. - \"DisruptionTarget\": Indicates whether the PodGroup is about to be terminated\n  due to disruption such as preemption.\n\nKnown reasons for the PodGroupInitiallyScheduled condition: - \"Unschedulable\": The PodGroup cannot be scheduled due to resource constraints,\n  affinity/anti-affinity rules, or insufficient capacity for the gang.\n- \"SchedulerError\": The PodGroup cannot be scheduled due to some internal error\n  that happened during scheduling, for example due to nodeAffinity parsing errors.\n\nKnown reasons for the DisruptionTarget condition: - \"PreemptionByScheduler\": The PodGroup was preempted by the scheduler to make room for\n  higher-priority PodGroups or Pods.",
    ["resourceClaimStatuses"] = "resourceClaimStatuses is status of resource claims."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupStatus _) {
    return map_PodGroupStatus;
}

[GoLazy] partial class lazyᴛmap_PodGroupTemplate { internal static map<@string, @string> map_PodGroupTemplate = new map<@string, @string>{
    [""] = "PodGroupTemplate represents a template for a set of pods with a scheduling policy.",
    ["name"] = "name is a unique identifier for the PodGroupTemplate within the Workload. It must be a DNS label. This field is immutable.",
    ["schedulingPolicy"] = "schedulingPolicy defines the scheduling policy for this PodGroupTemplate.",
    ["schedulingConstraints"] = "schedulingConstraints defines optional scheduling constraints (e.g. topology) for this PodGroupTemplate. This field is only available when the TopologyAwareWorkloadScheduling feature gate is enabled. This field is immutable.",
    ["resourceClaims"] = "resourceClaims defines which ResourceClaims may be shared among Pods in the group. Pods consume the devices allocated to a PodGroup's claim by defining a claim in its own Spec.ResourceClaims that matches the PodGroup's claim exactly. The claim must have the same name and refer to the same ResourceClaim or ResourceClaimTemplate.\n\nThis is a beta-level field and requires that the DRAWorkloadResourceClaims feature gate is enabled.\n\nThis field is immutable.",
    ["disruptionMode"] = "disruptionMode defines the mode in which a given PodGroup can be disrupted. One of Single, All. This field is immutable.",
    ["priorityClassName"] = "priorityClassName indicates the priority that should be considered when scheduling a pod group created from this template. This field is immutable.",
    ["priority"] = "priority is the value of priority of pod groups created from this template. Various system components use this field to find the priority of the pod group. The higher the value, the higher the priority. This field is immutable.",
    ["preemptionPolicy"] = "preemptionPolicy is the Policy for preempting pods/podgroups with lower priority. One of Never, PreemptLowerPriority. This field is immutable. This field is available only when the PodGroupPreemptionPolicy feature gate is enabled."
}; }

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ PodGroupTemplate _) {
    return map_PodGroupTemplate;
}

internal static map<@string, @string> map_SingleCompositeDisruptionMode = new map<@string, @string>{
    [""] = "SingleCompositeDisruptionMode means that individual children of a CompositePodGroup can be disrupted or preempted independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SingleCompositeDisruptionMode _) {
    return map_SingleCompositeDisruptionMode;
}

internal static map<@string, @string> map_SingleDisruptionMode = new map<@string, @string>{
    [""] = "SingleDisruptionMode specifies that children can be disrupted independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ SingleDisruptionMode _) {
    return map_SingleDisruptionMode;
}

internal static map<@string, @string> map_TopologyConstraint = new map<@string, @string>{
    [""] = "TopologyConstraint defines a topology constraint for a PodGroup.",
    ["key"] = "key specifies the key of the node label representing the topology domain. All pods within the PodGroup must be colocated within the same domain instance. Different PodGroups can land on different domain instances even if they derive from the same PodGroupTemplate. Examples: \"topology.kubernetes.io/rack\""
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TopologyConstraint _) {
    return map_TopologyConstraint;
}

internal static map<@string, @string> map_TypedLocalObjectReference = new map<@string, @string>{
    [""] = "TypedLocalObjectReference allows to reference typed object inside the same namespace.",
    ["apiGroup"] = "apiGroup is the group for the resource being referenced. If APIGroup is empty, the specified Kind must be in the core API group. For any other third-party types, setting APIGroup is required. It must be a DNS subdomain.",
    ["kind"] = "kind is the type of resource being referenced. It must be a path segment name.",
    ["name"] = "name is the name of resource being referenced. It must be a path segment name."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ TypedLocalObjectReference _) {
    return map_TypedLocalObjectReference;
}

internal static map<@string, @string> map_Workload = new map<@string, @string>{
    [""] = "Workload allows for expressing scheduling constraints that should be used when managing the lifecycle of workloads from the scheduling perspective, including scheduling, preemption, eviction and other phases. Workload API enablement is toggled by the GenericWorkload feature gate.",
    ["metadata"] = "metadata is the standard object metadata. More info: https://git.k8s.io/community/contributors/devel/sig-architecture/api-conventions.md#metadata",
    ["spec"] = "spec defines the desired behavior of a Workload."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ Workload _) {
    return map_Workload;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupAllDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupAllDisruptionMode indicates that all child groups must be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupAllDisruptionMode _) {
    return map_WorkloadCompositePodGroupAllDisruptionMode;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupBasicSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupBasicSchedulingPolicy indicates that the child groups of a composite group should be scheduled independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupBasicSchedulingPolicy _) {
    return map_WorkloadCompositePodGroupBasicSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupDisruptionMode defines how the child groups of a composite group can be disrupted. Exactly one mode must be set.",
    ["single"] = "single specifies that child groups can be disrupted independently from each other.",
    ["all"] = "all specifies that all child groups must be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupDisruptionMode _) {
    return map_WorkloadCompositePodGroupDisruptionMode;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupGangSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupGangSchedulingPolicy defines the parameters for gang scheduling of a composite group's child groups.",
    ["minGroupCount"] = "minGroupCount is the minimum number of child groups that must be schedulable at the same time for the scheduler to admit the entire composite group. This field is optional. If it is not specified, the controller should inject a context-specific sane default (e.g., the number of child groups). If set, it must be a positive integer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupGangSchedulingPolicy _) {
    return map_WorkloadCompositePodGroupGangSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupSchedulingConstraints = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupSchedulingConstraints defines composite-level scheduling constraints, such as topology, for a CompositePodGroup (a group of groups) managed by a workload controller.",
    ["topology"] = "topology specifies desired topological placements for all child groups within the composite group. If unset, no topology placement is requested."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupSchedulingConstraints _) {
    return map_WorkloadCompositePodGroupSchedulingConstraints;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupSchedulingPolicy defines the scheduling policy for a CompositePodGroup (a group of groups) managed by a workload controller. Exactly one policy must be set.",
    ["basic"] = "basic specifies that the child groups of this composite group should be scheduled independently.",
    ["gang"] = "gang specifies that the child groups of this composite group should be scheduled using all-or-nothing semantics."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupSchedulingPolicy _) {
    return map_WorkloadCompositePodGroupSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadCompositePodGroupSingleDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadCompositePodGroupSingleDisruptionMode indicates that child groups can be disrupted independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadCompositePodGroupSingleDisruptionMode _) {
    return map_WorkloadCompositePodGroupSingleDisruptionMode;
}

internal static map<@string, @string> map_WorkloadList = new map<@string, @string>{
    [""] = "WorkloadList contains a list of Workload resources.",
    ["metadata"] = "Standard list metadata.",
    ["items"] = "Items is the list of Workloads."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadList _) {
    return map_WorkloadList;
}

internal static map<@string, @string> map_WorkloadPodGroupAllDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadPodGroupAllDisruptionMode indicates that all pods in the group must be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupAllDisruptionMode _) {
    return map_WorkloadPodGroupAllDisruptionMode;
}

internal static map<@string, @string> map_WorkloadPodGroupBasicSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadPodGroupBasicSchedulingPolicy indicates standard Kubernetes scheduling behavior."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupBasicSchedulingPolicy _) {
    return map_WorkloadPodGroupBasicSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadPodGroupDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadPodGroupDisruptionMode defines how individual pods within a group can be disrupted. Exactly one mode must be set.",
    ["single"] = "single specifies that pods can be disrupted independently from each other.",
    ["all"] = "all specifies that all pods in the group must be disrupted together."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupDisruptionMode _) {
    return map_WorkloadPodGroupDisruptionMode;
}

internal static map<@string, @string> map_WorkloadPodGroupGangSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadPodGroupGangSchedulingPolicy defines the parameters for gang (all-or-nothing) scheduling.",
    ["minCount"] = "minCount is the minimum number of pods that must be scheduled at the same time for the scheduler to admit the entire group. This field is optional. If it is not specified, the controller should inject a context-specific sane default (e.g., parallelism for a Job). If set, it must be a positive integer."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupGangSchedulingPolicy _) {
    return map_WorkloadPodGroupGangSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadPodGroupResourceClaim = new map<@string, @string>{
    [""] = "WorkloadPodGroupResourceClaim references a dynamic resource claim that is shared across pods in the group.",
    ["name"] = "name uniquely identifies this resource claim inside the group. This field is required. It must be a DNS_LABEL.",
    ["resourceClaimName"] = "resourceClaimName is the name of a ResourceClaim object in the same namespace. This field is optional. If it is not specified, no resource claim is used. If set, it must be a DNS subdomain.",
    ["resourceClaimTemplateName"] = "resourceClaimTemplateName is the name of a ResourceClaimTemplate object in the same namespace. This field is optional. If it is not specified, no resource claim template is used. If set, it must be a DNS subdomain."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupResourceClaim _) {
    return map_WorkloadPodGroupResourceClaim;
}

internal static map<@string, @string> map_WorkloadPodGroupSchedulingConstraints = new map<@string, @string>{
    [""] = "WorkloadPodGroupSchedulingConstraints defines leaf-level scheduling constraints, such as topology.",
    ["topology"] = "topology specifies desired topological placements for all pods within the pod group. If unset, no topology placement is requested."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupSchedulingConstraints _) {
    return map_WorkloadPodGroupSchedulingConstraints;
}

internal static map<@string, @string> map_WorkloadPodGroupSchedulingPolicy = new map<@string, @string>{
    [""] = "WorkloadPodGroupSchedulingPolicy defines the scheduling policy for a group of pods managed by a workload controller. Exactly one policy must be set.",
    ["basic"] = "basic specifies that standard, pod-by-pod Kubernetes scheduling behavior should be used.",
    ["gang"] = "gang specifies all-or-nothing scheduling semantics."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupSchedulingPolicy _) {
    return map_WorkloadPodGroupSchedulingPolicy;
}

internal static map<@string, @string> map_WorkloadPodGroupSingleDisruptionMode = new map<@string, @string>{
    [""] = "WorkloadPodGroupSingleDisruptionMode indicates that individual pods can be disrupted independently."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadPodGroupSingleDisruptionMode _) {
    return map_WorkloadPodGroupSingleDisruptionMode;
}

internal static map<@string, @string> map_WorkloadReference = new map<@string, @string>{
    [""] = "WorkloadReference references the Workload object together with the template that was used to create a particular PodGroup.",
    ["workloadName"] = "workloadName is the name of the Workload object that contains a template that was used when creating a pod group. It must be a DNS name. This field is required.",
    ["templateName"] = "templateName is the name of a template within the Workload object that was used to create a pod group. It must be a DNS label. This field is required."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadReference _) {
    return map_WorkloadReference;
}

internal static map<@string, @string> map_WorkloadSpec = new map<@string, @string>{
    [""] = "WorkloadSpec defines the desired state of a Workload.",
    ["controllerRef"] = "controllerRef is an optional reference to the controlling object, such as a Deployment or Job. This field is intended for use by tools like CLIs to provide a link back to the original workload definition. This field is immutable.",
    ["podGroupTemplates"] = "podGroupTemplates is the list of templates that make up the Workload. The maximum number of templates is 8. Templates cannot be added or removed after the workload is created. Existing templates may still be updated where their individual fields allow it. Exactly one of CompositePodGroupTemplates and PodGroupTemplates must be set.",
    ["compositePodGroupTemplates"] = "compositePodGroupTemplates is the list of CompositePodGroup templates that make up the Workload. The maximum number of templates is 8. This field is immutable. Exactly one of CompositePodGroupTemplates and PodGroupTemplates must be set.\n\nThis field is used only when the CompositePodGroup feature gate is enabled."
};

internal static map<@string, @string> SwaggerDoc⁔(/*this*/ WorkloadSpec _) {
    return map_WorkloadSpec;
}

} // end v1alpha3_package
