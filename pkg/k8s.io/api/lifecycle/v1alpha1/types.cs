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

namespace go.k8s.io.api.lifecycle;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using apimachinerytypes = global::go.k8s.io.apimachinery.pkg.types_package;
using types = global::go.k8s.io.apimachinery.pkg.types_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1alpha1_package {

public static readonly @string EvictionResponderImperativeEviction = "imperative-eviction.k8s.io/evictor"u8;

partial struct EvictionRequest {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:",inline"`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public EvictionRequestSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public EvictionRequestStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct EvictionRequestSpec {
    public EvictionRequestTarget Target; /*`json:"target" protobuf:"bytes,1,opt,name=target"`*/
    public @string Requester; /*`json:"requester" protobuf:"bytes,2,opt,name=requester"`*/
    public EvictionRequestIntent Intent; /*`json:"intent" protobuf:"bytes,3,opt,name=intent,casttype=EvictionRequestIntent"`*/
}

partial struct EvictionRequestTarget {
    public ж<EvictionRequestPodReference> Pod; /*`json:"pod,omitempty" protobuf:"bytes,1,opt,name=pod"`*/
}

partial struct EvictionRequestPodReference {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public apimachinerytypes.UID UID; /*`json:"uid" protobuf:"bytes,2,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
}

partial struct EvictionRequestIntent /*@string*/;

public static readonly EvictionRequestIntent EvictionRequestIntentEviction = "Eviction"u8;
public static readonly EvictionRequestIntent EvictionRequestIntentWithdrawn = "Withdrawn"u8;

partial struct EvictionRequestStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,2,opt,name=observedGeneration"`*/
}

partial struct EvictionRequestList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:",inline"`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<EvictionRequest> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Eviction {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:",inline"`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public EvictionSpec Spec; /*`json:"spec" protobuf:"bytes,2,opt,name=spec"`*/
    public EvictionStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct EvictionParticipantRole /*@string*/;

public static readonly EvictionParticipantRole EvictionParticipantRoleRequester = "requester"u8;
public static readonly EvictionParticipantRole EvictionParticipantRoleResponder = "responder"u8;
public static readonly EvictionParticipantRole EvictionParticipantRoleRequesterResponder = "requester-responder"u8;

partial struct EvictionSpec {
    public EvictionTarget Target; /*`json:"target" protobuf:"bytes,1,opt,name=target"`*/
}

partial struct EvictionTarget {
    public ж<EvictionPodReference> Pod; /*`json:"pod,omitempty" protobuf:"bytes,1,opt,name=pod"`*/
}

partial struct EvictionPodReference {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public apimachinerytypes.UID UID; /*`json:"uid" protobuf:"bytes,2,opt,name=uid,casttype=k8s.io/apimachinery/pkg/types.UID"`*/
}

partial struct EvictionStatus {
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,1,rep,name=conditions"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,2,opt,name=observedGeneration"`*/
    public slice<Requester> Requesters; /*`json:"requesters,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,3,rep,name=requesters"`*/
    public slice<TargetResponder> TargetResponders; /*`json:"targetResponders,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,4,rep,name=targetResponders"`*/
    public slice<ResponderStatus> Responders; /*`json:"responders,omitempty" patchStrategy:"merge" patchMergeKey:"name" protobuf:"bytes,5,rep,name=responders"`*/
}

partial struct EvictionConditionType /*@string*/;

public static readonly EvictionConditionType EvictionConditionFailed = "Failed"u8;
public static readonly EvictionConditionType EvictionConditionTargetEvicted = "TargetEvicted"u8;

partial struct EvictionConditionReason /*@string*/;

public static readonly EvictionConditionReason EvictionConditionReasonAwaitingEviction = "AwaitingEviction"u8;
public static readonly EvictionConditionReason EvictionConditionReasonEvictionInvalid = "EvictionInvalid"u8;
public static readonly EvictionConditionReason EvictionConditionReasonCanceledDueToNoRequesters = "CanceledDueToNoRequesters"u8;
public static readonly EvictionConditionReason EvictionConditionReasonSucceeded = "Succeeded"u8;
public static readonly EvictionConditionReason EvictionConditionReasonNoFurtherResponder = "NoFurtherResponder"u8;
public static readonly EvictionConditionReason EvictionConditionReasonPodDeleted = "PodDeleted"u8;
public static readonly EvictionConditionReason EvictionConditionReasonPodTerminal = "PodTerminal"u8;
public static readonly EvictionConditionReason EvictionConditionReasonEvictionFailed = "EvictionFailed"u8;

partial struct Requester {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public RequesterIntent Intent; /*`json:"intent" protobuf:"bytes,2,opt,name=intent,casttype=RequesterIntent"`*/
}

partial struct RequesterIntent /*@string*/;

public static readonly RequesterIntent RequesterIntentEviction = "Eviction"u8;
public static readonly RequesterIntent RequesterIntentWithdrawn = "Withdrawn"u8;

partial struct TargetResponder {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ж<int32> Priority; /*`json:"priority" protobuf:"varint,2,opt,name=priority"`*/
    public ResponderStateType State; /*`json:"state" protobuf:"bytes,3,opt,name=state,casttype=ResponderStateType"`*/
}

partial struct ResponderStateType /*@string*/;

public static readonly ResponderStateType ResponderStateInactive = "Inactive"u8;
public static readonly ResponderStateType ResponderStateActive = "Active"u8;
public static readonly ResponderStateType ResponderStateInterrupted = "Interrupted"u8;
public static readonly ResponderStateType ResponderStateCanceled = "Canceled"u8;
public static readonly ResponderStateType ResponderStateCompleted = "Completed"u8;

partial struct ResponderStatus {
    public @string Name; /*`json:"name" protobuf:"bytes,1,opt,name=name"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty" protobuf:"bytes,2,opt,name=startTime"`*/
    public ж<metav1.Time> HeartbeatTime; /*`json:"heartbeatTime,omitempty" protobuf:"bytes,3,opt,name=heartbeatTime"`*/
    public ж<metav1.Time> ExpectedCompletionTime; /*`json:"expectedCompletionTime,omitempty" protobuf:"bytes,4,opt,name=expectedCompletionTime"`*/
    public ж<metav1.Time> CompletionTime; /*`json:"completionTime,omitempty" protobuf:"bytes,5,opt,name=completionTime"`*/
    public ж<@string> Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct EvictionList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:",inline"`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Eviction> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1alpha1_package
