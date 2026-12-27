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

namespace go.k8s.io.apimachinery.pkg.apis.testapigroup;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ConditionStatus /*@string*/;

partial struct CarpConditionType /*@string*/;

partial struct CarpPhase /*@string*/;

partial struct RestartPolicy /*@string*/;

partial struct Carp {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public CarpSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public CarpStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct CarpStatus {
    public CarpPhase Phase; /*`json:"phase,omitempty" protobuf:"bytes,1,opt,name=phase,casttype=CarpPhase"`*/
    public slice<CarpCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,2,opt,name=conditions"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,3,opt,name=message"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string HostIP; /*`json:"hostIP,omitempty" protobuf:"bytes,5,opt,name=hostIP"`*/
    public @string CarpIP; /*`json:"carpIP,omitempty" protobuf:"bytes,6,opt,name=carpIP"`*/
    public ж<metav1.Time> StartTime; /*`json:"startTime,omitempty" protobuf:"bytes,7,opt,name=startTime"`*/
    public slice<CarpInfo> Infos; /*`json:"infos,omitempty" protobuf:"bytes,8,rep,name=infos"`*/
}

partial struct CarpCondition {
    public CarpConditionType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=CarpConditionType"`*/
    public ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,opt,name=status,casttype=ConditionStatus"`*/
    public metav1.Time LastProbeTime; /*`json:"lastProbeTime,omitempty" protobuf:"bytes,3,opt,name=lastProbeTime"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,4,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,5,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,6,opt,name=message"`*/
}

partial struct CarpInfo {
    public int64 A; /*`json:"a" protobuf:"bytes,1,name=a"`*/
    public @string B; /*`json:"b" protobuf:"bytes,2,name=b"`*/
    public ж<@string> C; /*`json:"c,omitempty" protobuf:"bytes,4,opt,name=c"`*/
    public @string Data; /*`json:"data" protobuf:"bytes,3,name=data"`*/
}

partial struct CarpSpec {
    public RestartPolicy RestartPolicy; /*`json:"restartPolicy,omitempty" protobuf:"bytes,3,opt,name=restartPolicy,casttype=RestartPolicy"`*/
    public ж<int64> TerminationGracePeriodSeconds; /*`json:"terminationGracePeriodSeconds,omitempty" protobuf:"varint,4,opt,name=terminationGracePeriodSeconds"`*/
    public ж<int64> ActiveDeadlineSeconds; /*`json:"activeDeadlineSeconds,omitempty" protobuf:"varint,5,opt,name=activeDeadlineSeconds"`*/
    public map<@string, @string> NodeSelector; /*`json:"nodeSelector,omitempty" protobuf:"bytes,7,rep,name=nodeSelector"`*/
    public @string ServiceAccountName; /*`json:"serviceAccountName,omitempty" protobuf:"bytes,8,opt,name=serviceAccountName"`*/
    public @string DeprecatedServiceAccount; /*`json:"deprecatedServiceAccount,omitempty" protobuf:"bytes,9,opt,name=deprecatedServiceAccount"`*/
    public @string NodeName; /*`json:"nodeName,omitempty" protobuf:"bytes,10,opt,name=nodeName"`*/
    public bool HostNetwork; /*`json:"hostNetwork,omitempty" protobuf:"varint,11,opt,name=hostNetwork"`*/
    public bool HostPID; /*`json:"hostPID,omitempty" protobuf:"varint,12,opt,name=hostPID"`*/
    public bool HostIPC; /*`json:"hostIPC,omitempty" protobuf:"varint,13,opt,name=hostIPC"`*/
    public @string Hostname; /*`json:"hostname,omitempty" protobuf:"bytes,16,opt,name=hostname"`*/
    public @string Subdomain; /*`json:"subdomain,omitempty" protobuf:"bytes,17,opt,name=subdomain"`*/
    public @string SchedulerName; /*`json:"schedulerName,omitempty" protobuf:"bytes,19,opt,name=schedulerName"`*/
}

partial struct CarpList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<Carp> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v1_package
