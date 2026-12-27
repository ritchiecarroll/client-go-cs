/*
Copyright 2021 The Kubernetes Authors.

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

namespace go.k8s.io.api.policy;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using intstr = global::go.k8s.io.apimachinery.pkg.util.intstr_package;
using global::go.k8s.io.apimachinery.pkg.util;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

public static readonly metav1.CauseType DisruptionBudgetCause = "DisruptionBudget"u8;

partial struct PodDisruptionBudgetSpec {
    public ж<intstr.IntOrString> MinAvailable; /*`json:"minAvailable,omitempty" protobuf:"bytes,1,opt,name=minAvailable"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" patchStrategy:"replace" protobuf:"bytes,2,opt,name=selector"`*/
    public ж<intstr.IntOrString> MaxUnavailable; /*`json:"maxUnavailable,omitempty" protobuf:"bytes,3,opt,name=maxUnavailable"`*/
    public ж<UnhealthyPodEvictionPolicyType> UnhealthyPodEvictionPolicy; /*`json:"unhealthyPodEvictionPolicy,omitempty" protobuf:"bytes,4,opt,name=unhealthyPodEvictionPolicy"`*/
}

partial struct UnhealthyPodEvictionPolicyType /*@string*/;

public static readonly UnhealthyPodEvictionPolicyType IfHealthyBudget = "IfHealthyBudget"u8;
public static readonly UnhealthyPodEvictionPolicyType AlwaysAllow = "AlwaysAllow"u8;

partial struct PodDisruptionBudgetStatus {
    public int64 ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public map<@string, metav1.Time> DisruptedPods; /*`json:"disruptedPods,omitempty" protobuf:"bytes,2,rep,name=disruptedPods"`*/
    public int32 DisruptionsAllowed; /*`json:"disruptionsAllowed" protobuf:"varint,3,opt,name=disruptionsAllowed"`*/
    public int32 CurrentHealthy; /*`json:"currentHealthy" protobuf:"varint,4,opt,name=currentHealthy"`*/
    public int32 DesiredHealthy; /*`json:"desiredHealthy" protobuf:"varint,5,opt,name=desiredHealthy"`*/
    public int32 ExpectedPods; /*`json:"expectedPods" protobuf:"varint,6,opt,name=expectedPods"`*/
    public slice<metav1.Condition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" protobuf:"bytes,7,rep,name=conditions"`*/
}

public static readonly @string DisruptionAllowedCondition = "DisruptionAllowed"u8;
public static readonly @string SyncFailedReason = "SyncFailed"u8;
public static readonly @string SufficientPodsReason = "SufficientPods"u8;
public static readonly @string InsufficientPodsReason = "InsufficientPods"u8;

partial struct PodDisruptionBudget {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public PodDisruptionBudgetSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public PodDisruptionBudgetStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct PodDisruptionBudgetList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<PodDisruptionBudget> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Eviction {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ж<metav1.DeleteOptions> DeleteOptions; /*`json:"deleteOptions,omitempty" protobuf:"bytes,2,opt,name=deleteOptions"`*/
}

} // end v1_package
