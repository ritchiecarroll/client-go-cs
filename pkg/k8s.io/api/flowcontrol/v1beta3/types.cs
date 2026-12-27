/*
Copyright 2022 The Kubernetes Authors.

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

namespace go.k8s.io.api.flowcontrol;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1beta3_package {

public static readonly @string APIGroupAll = "*"u8;
public static readonly @string ResourceAll = "*"u8;
public static readonly @string VerbAll = "*"u8;
public static readonly @string NonResourceAll = "*"u8;
public static readonly @string NameAll = "*"u8;
public static readonly @string NamespaceEvery = "*"u8;

public static readonly @string PriorityLevelConfigurationNameExempt = "exempt"u8;
public static readonly @string PriorityLevelConfigurationNameCatchAll = "catch-all"u8;
public static readonly @string FlowSchemaNameExempt = "exempt"u8;
public static readonly @string FlowSchemaNameCatchAll = "catch-all"u8;

public static readonly @string FlowSchemaConditionDangling = "Dangling"u8;
public static readonly @string PriorityLevelConfigurationConditionConcurrencyShared = "ConcurrencyShared"u8;

public const int32 FlowSchemaMaxMatchingPrecedence = 10000;

public static readonly @string ResponseHeaderMatchedPriorityLevelConfigurationUID = "X-Kubernetes-PF-PriorityLevel-UID"u8;
public static readonly @string ResponseHeaderMatchedFlowSchemaUID = "X-Kubernetes-PF-FlowSchema-UID"u8;

public static readonly @string AutoUpdateAnnotationKey = "apf.kubernetes.io/autoupdate-spec"u8;

public static readonly @string PriorityLevelPreserveZeroConcurrencySharesKey = "flowcontrol.k8s.io/v1beta3-preserve-zero-concurrency-shares"u8;

partial struct FlowSchema {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public FlowSchemaSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public FlowSchemaStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct FlowSchemaList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<FlowSchema> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct FlowSchemaSpec {
    public PriorityLevelConfigurationReference PriorityLevelConfiguration; /*`json:"priorityLevelConfiguration" protobuf:"bytes,1,opt,name=priorityLevelConfiguration"`*/
    public int32 MatchingPrecedence; /*`json:"matchingPrecedence" protobuf:"varint,2,opt,name=matchingPrecedence"`*/
    public ж<FlowDistinguisherMethod> DistinguisherMethod; /*`json:"distinguisherMethod,omitempty" protobuf:"bytes,3,opt,name=distinguisherMethod"`*/
    public slice<PolicyRulesWithSubjects> Rules; /*`json:"rules,omitempty" protobuf:"bytes,4,rep,name=rules"`*/
}

partial struct FlowDistinguisherMethodType /*@string*/;

public static readonly FlowDistinguisherMethodType FlowDistinguisherMethodByUserType = "ByUser"u8;
public static readonly FlowDistinguisherMethodType FlowDistinguisherMethodByNamespaceType = "ByNamespace"u8;

partial struct FlowDistinguisherMethod {
    public FlowDistinguisherMethodType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
}

partial struct PriorityLevelConfigurationReference {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct PolicyRulesWithSubjects {
    public slice<Subject> Subjects; /*`json:"subjects" protobuf:"bytes,1,rep,name=subjects"`*/
    public slice<ResourcePolicyRule> ResourceRules; /*`json:"resourceRules,omitempty" protobuf:"bytes,2,opt,name=resourceRules"`*/
    public slice<NonResourcePolicyRule> NonResourceRules; /*`json:"nonResourceRules,omitempty" protobuf:"bytes,3,opt,name=nonResourceRules"`*/
}

partial struct Subject {
    public SubjectKind Kind; /*`json:"kind" protobuf:"bytes,1,opt,name=kind"`*/
    public ж<UserSubject> User; /*`json:"user,omitempty" protobuf:"bytes,2,opt,name=user"`*/
    public ж<GroupSubject> Group; /*`json:"group,omitempty" protobuf:"bytes,3,opt,name=group"`*/
    public ж<ServiceAccountSubject> ServiceAccount; /*`json:"serviceAccount,omitempty" protobuf:"bytes,4,opt,name=serviceAccount"`*/
}

partial struct SubjectKind /*@string*/;

public static readonly SubjectKind SubjectKindUser = "User"u8;
public static readonly SubjectKind SubjectKindGroup = "Group"u8;
public static readonly SubjectKind SubjectKindServiceAccount = "ServiceAccount"u8;

partial struct UserSubject {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct GroupSubject {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
}

partial struct ServiceAccountSubject {
    public @string Namespace; /*`json:"namespace" protobuf:"bytes,1,opt,name=namespace"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,2,opt,name=name"`*/
}

partial struct ResourcePolicyRule {
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,1,rep,name=verbs"`*/
    public slice<@string> APIGroups; /*`json:"apiGroups" protobuf:"bytes,2,rep,name=apiGroups"`*/
    public slice<@string> Resources; /*`json:"resources" protobuf:"bytes,3,rep,name=resources"`*/
    public bool ClusterScope; /*`json:"clusterScope,omitempty" protobuf:"varint,4,opt,name=clusterScope"`*/
    public slice<@string> Namespaces; /*`json:"namespaces" protobuf:"bytes,5,rep,name=namespaces"`*/
}

partial struct NonResourcePolicyRule {
    public slice<@string> Verbs; /*`json:"verbs" protobuf:"bytes,1,rep,name=verbs"`*/
    public slice<@string> NonResourceURLs; /*`json:"nonResourceURLs" protobuf:"bytes,6,rep,name=nonResourceURLs"`*/
}

partial struct FlowSchemaStatus {
    public slice<FlowSchemaCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
}

partial struct FlowSchemaCondition {
    public FlowSchemaConditionType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type"`*/
    public ConditionStatus Status; /*`json:"status,omitempty" protobuf:"bytes,2,opt,name=status"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct FlowSchemaConditionType /*@string*/;

partial struct PriorityLevelConfiguration {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PriorityLevelConfigurationSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public PriorityLevelConfigurationStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PriorityLevelConfigurationList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PriorityLevelConfiguration> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct PriorityLevelConfigurationSpec {
    public PriorityLevelEnablement Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
    public ж<LimitedPriorityLevelConfiguration> Limited; /*`json:"limited,omitempty" protobuf:"bytes,2,opt,name=limited"`*/
    public ж<ExemptPriorityLevelConfiguration> Exempt; /*`json:"exempt,omitempty" protobuf:"bytes,3,opt,name=exempt"`*/
}

partial struct PriorityLevelEnablement /*@string*/;

public static readonly PriorityLevelEnablement PriorityLevelEnablementExempt = "Exempt"u8;
public static readonly PriorityLevelEnablement PriorityLevelEnablementLimited = "Limited"u8;

partial struct LimitedPriorityLevelConfiguration {
    public int32 NominalConcurrencyShares; /*`json:"nominalConcurrencyShares" protobuf:"varint,1,opt,name=nominalConcurrencyShares"`*/
    public LimitResponse LimitResponse; /*`json:"limitResponse,omitempty" protobuf:"bytes,2,opt,name=limitResponse"`*/
    public ж<int32> LendablePercent; /*`json:"lendablePercent,omitempty" protobuf:"varint,3,opt,name=lendablePercent"`*/
    public ж<int32> BorrowingLimitPercent; /*`json:"borrowingLimitPercent,omitempty" protobuf:"varint,4,opt,name=borrowingLimitPercent"`*/
}

partial struct ExemptPriorityLevelConfiguration {
    public ж<int32> NominalConcurrencyShares; /*`json:"nominalConcurrencyShares,omitempty" protobuf:"varint,1,opt,name=nominalConcurrencyShares"`*/
    public ж<int32> LendablePercent; /*`json:"lendablePercent,omitempty" protobuf:"varint,2,opt,name=lendablePercent"`*/
}

partial struct LimitResponse {
    public LimitResponseType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type"`*/
    public ж<QueuingConfiguration> Queuing; /*`json:"queuing,omitempty" protobuf:"bytes,2,opt,name=queuing"`*/
}

partial struct LimitResponseType /*@string*/;

public static readonly LimitResponseType LimitResponseTypeQueue = "Queue"u8;
public static readonly LimitResponseType LimitResponseTypeReject = "Reject"u8;

partial struct QueuingConfiguration {
    public int32 Queues; /*`json:"queues" protobuf:"varint,1,opt,name=queues"`*/
    public int32 HandSize; /*`json:"handSize" protobuf:"varint,2,opt,name=handSize"`*/
    public int32 QueueLengthLimit; /*`json:"queueLengthLimit" protobuf:"varint,3,opt,name=queueLengthLimit"`*/
}

partial struct PriorityLevelConfigurationConditionType /*@string*/;

partial struct PriorityLevelConfigurationStatus {
    public slice<PriorityLevelConfigurationCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
}

partial struct PriorityLevelConfigurationCondition {
    public PriorityLevelConfigurationConditionType Type; /*`json:"type,omitempty" protobuf:"bytes,1,opt,name=type"`*/
    public ConditionStatus Status; /*`json:"status,omitempty" protobuf:"bytes,2,opt,name=status"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
}

partial struct ConditionStatus /*@string*/;

public static readonly ConditionStatus ConditionTrue = "True"u8;
public static readonly ConditionStatus ConditionFalse = "False"u8;
public static readonly ConditionStatus ConditionUnknown = "Unknown"u8;

} // end v1beta3_package
