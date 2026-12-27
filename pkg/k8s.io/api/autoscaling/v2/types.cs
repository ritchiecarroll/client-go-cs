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

namespace go.k8s.io.api.autoscaling;

using v1 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using global::go.k8s.io.apimachinery.pkg.api;

partial class v2_package {

partial struct HorizontalPodAutoscaler {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public HorizontalPodAutoscalerSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public HorizontalPodAutoscalerStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct HorizontalPodAutoscalerSpec {
    public CrossVersionObjectReference ScaleTargetRef; /*`json:"scaleTargetRef" protobuf:"bytes,1,opt,name=scaleTargetRef"`*/
    public ж<int32> MinReplicas; /*`json:"minReplicas,omitempty" protobuf:"varint,2,opt,name=minReplicas"`*/
    public int32 MaxReplicas; /*`json:"maxReplicas" protobuf:"varint,3,opt,name=maxReplicas"`*/
    public slice<MetricSpec> Metrics; /*`json:"metrics,omitempty" protobuf:"bytes,4,rep,name=metrics"`*/
    public ж<HorizontalPodAutoscalerBehavior> Behavior; /*`json:"behavior,omitempty" protobuf:"bytes,5,opt,name=behavior"`*/
}

partial struct CrossVersionObjectReference {
    public @string Kind; /*`json:"kind" protobuf:"bytes,1,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,2,opt,name=name"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,3,opt,name=apiVersion"`*/
}

partial struct MetricSpec {
    public MetricSourceType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public ж<ObjectMetricSource> Object; /*`json:"object,omitempty" protobuf:"bytes,2,opt,name=object"`*/
    public ж<PodsMetricSource> Pods; /*`json:"pods,omitempty" protobuf:"bytes,3,opt,name=pods"`*/
    public ж<ResourceMetricSource> Resource; /*`json:"resource,omitempty" protobuf:"bytes,4,opt,name=resource"`*/
    public ж<ContainerResourceMetricSource> ContainerResource; /*`json:"containerResource,omitempty" protobuf:"bytes,7,opt,name=containerResource"`*/
    public ж<ExternalMetricSource> External; /*`json:"external,omitempty" protobuf:"bytes,5,opt,name=external"`*/
}

partial struct HorizontalPodAutoscalerBehavior {
    public ж<HPAScalingRules> ScaleUp; /*`json:"scaleUp,omitempty" protobuf:"bytes,1,opt,name=scaleUp"`*/
    public ж<HPAScalingRules> ScaleDown; /*`json:"scaleDown,omitempty" protobuf:"bytes,2,opt,name=scaleDown"`*/
}

partial struct ScalingPolicySelect /*@string*/;

public static readonly ScalingPolicySelect MaxChangePolicySelect = "Max"u8;
public static readonly ScalingPolicySelect MinChangePolicySelect = "Min"u8;
public static readonly ScalingPolicySelect DisabledPolicySelect = "Disabled"u8;

partial struct HPAScalingRules {
    public ж<int32> StabilizationWindowSeconds; /*`json:"stabilizationWindowSeconds,omitempty" protobuf:"varint,3,opt,name=stabilizationWindowSeconds"`*/
    public ж<ScalingPolicySelect> SelectPolicy; /*`json:"selectPolicy,omitempty" protobuf:"bytes,1,opt,name=selectPolicy"`*/
    public slice<HPAScalingPolicy> Policies; /*`json:"policies,omitempty" listType:"atomic" protobuf:"bytes,2,rep,name=policies"`*/
    public ж<resource.Quantity> Tolerance; /*`json:"tolerance,omitempty" protobuf:"bytes,4,opt,name=tolerance"`*/
}

partial struct HPAScalingPolicyType /*@string*/;

public static readonly HPAScalingPolicyType PodsScalingPolicy = "Pods"u8;
public static readonly HPAScalingPolicyType PercentScalingPolicy = "Percent"u8;

partial struct HPAScalingPolicy {
    public HPAScalingPolicyType Type; /*`json:"type" protobuf:"bytes,1,opt,name=type,casttype=HPAScalingPolicyType"`*/
    public int32 Value; /*`json:"value" protobuf:"varint,2,opt,name=value"`*/
    public int32 PeriodSeconds; /*`json:"periodSeconds" protobuf:"varint,3,opt,name=periodSeconds"`*/
}

partial struct MetricSourceType /*@string*/;

public static readonly MetricSourceType ObjectMetricSourceType = "Object"u8;
public static readonly MetricSourceType PodsMetricSourceType = "Pods"u8;
public static readonly MetricSourceType ResourceMetricSourceType = "Resource"u8;
public static readonly MetricSourceType ContainerResourceMetricSourceType = "ContainerResource"u8;
public static readonly MetricSourceType ExternalMetricSourceType = "External"u8;

partial struct ObjectMetricSource {
    public CrossVersionObjectReference DescribedObject; /*`json:"describedObject" protobuf:"bytes,1,name=describedObject"`*/
    public MetricTarget Target; /*`json:"target" protobuf:"bytes,2,name=target"`*/
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,3,name=metric"`*/
}

partial struct PodsMetricSource {
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,1,name=metric"`*/
    public MetricTarget Target; /*`json:"target" protobuf:"bytes,2,name=target"`*/
}

partial struct ResourceMetricSource {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public MetricTarget Target; /*`json:"target" protobuf:"bytes,2,name=target"`*/
}

partial struct ContainerResourceMetricSource {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public MetricTarget Target; /*`json:"target" protobuf:"bytes,2,name=target"`*/
    public @string Container; /*`json:"container" protobuf:"bytes,3,opt,name=container"`*/
}

partial struct ExternalMetricSource {
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,1,name=metric"`*/
    public MetricTarget Target; /*`json:"target" protobuf:"bytes,2,name=target"`*/
}

partial struct MetricIdentifier {
    public @string Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,name=selector"`*/
}

partial struct MetricTarget {
    public MetricTargetType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public ж<resource.Quantity> Value; /*`json:"value,omitempty" protobuf:"bytes,2,opt,name=value"`*/
    public ж<resource.Quantity> AverageValue; /*`json:"averageValue,omitempty" protobuf:"bytes,3,opt,name=averageValue"`*/
    public ж<int32> AverageUtilization; /*`json:"averageUtilization,omitempty" protobuf:"bytes,4,opt,name=averageUtilization"`*/
}

partial struct MetricTargetType /*@string*/;

public static readonly MetricTargetType UtilizationMetricType = "Utilization"u8;
public static readonly MetricTargetType ValueMetricType = "Value"u8;
public static readonly MetricTargetType AverageValueMetricType = "AverageValue"u8;

partial struct HorizontalPodAutoscalerStatus {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public ж<metav1.Time> LastScaleTime; /*`json:"lastScaleTime,omitempty" protobuf:"bytes,2,opt,name=lastScaleTime"`*/
    public int32 CurrentReplicas; /*`json:"currentReplicas,omitempty" protobuf:"varint,3,opt,name=currentReplicas"`*/
    public int32 DesiredReplicas; /*`json:"desiredReplicas" protobuf:"varint,4,opt,name=desiredReplicas"`*/
    public slice<MetricStatus> CurrentMetrics; /*`json:"currentMetrics" protobuf:"bytes,5,rep,name=currentMetrics"`*/
    public slice<HorizontalPodAutoscalerCondition> Conditions; /*`json:"conditions,omitempty" patchStrategy:"merge" patchMergeKey:"type" listType:"map" protobuf:"bytes,6,rep,name=conditions"`*/
}

partial struct HorizontalPodAutoscalerConditionType /*@string*/;

public static readonly HorizontalPodAutoscalerConditionType ScalingActive = "ScalingActive"u8;
public static readonly HorizontalPodAutoscalerConditionType AbleToScale = "AbleToScale"u8;
public static readonly HorizontalPodAutoscalerConditionType ScalingLimited = "ScalingLimited"u8;
public static readonly HorizontalPodAutoscalerConditionType ScaledToZero = "ScaledToZero"u8;

partial struct HorizontalPodAutoscalerCondition {
    public HorizontalPodAutoscalerConditionType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public v1.ConditionStatus Status; /*`json:"status" protobuf:"bytes,2,name=status"`*/
    public metav1.Time LastTransitionTime; /*`json:"lastTransitionTime,omitempty" protobuf:"bytes,3,opt,name=lastTransitionTime"`*/
    public @string Reason; /*`json:"reason,omitempty" protobuf:"bytes,4,opt,name=reason"`*/
    public @string Message; /*`json:"message,omitempty" protobuf:"bytes,5,opt,name=message"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,6,opt,name=observedGeneration"`*/
}

partial struct MetricStatus {
    public MetricSourceType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public ж<ObjectMetricStatus> Object; /*`json:"object,omitempty" protobuf:"bytes,2,opt,name=object"`*/
    public ж<PodsMetricStatus> Pods; /*`json:"pods,omitempty" protobuf:"bytes,3,opt,name=pods"`*/
    public ж<ResourceMetricStatus> Resource; /*`json:"resource,omitempty" protobuf:"bytes,4,opt,name=resource"`*/
    public ж<ContainerResourceMetricStatus> ContainerResource; /*`json:"containerResource,omitempty" protobuf:"bytes,7,opt,name=containerResource"`*/
    public ж<ExternalMetricStatus> External; /*`json:"external,omitempty" protobuf:"bytes,5,opt,name=external"`*/
}

partial struct ObjectMetricStatus {
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,1,name=metric"`*/
    public MetricValueStatus Current; /*`json:"current" protobuf:"bytes,2,name=current"`*/
    public CrossVersionObjectReference DescribedObject; /*`json:"describedObject" protobuf:"bytes,3,name=describedObject"`*/
}

partial struct PodsMetricStatus {
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,1,name=metric"`*/
    public MetricValueStatus Current; /*`json:"current" protobuf:"bytes,2,name=current"`*/
}

partial struct ResourceMetricStatus {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public MetricValueStatus Current; /*`json:"current" protobuf:"bytes,2,name=current"`*/
}

partial struct ContainerResourceMetricStatus {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public MetricValueStatus Current; /*`json:"current" protobuf:"bytes,2,name=current"`*/
    public @string Container; /*`json:"container" protobuf:"bytes,3,opt,name=container"`*/
}

partial struct ExternalMetricStatus {
    public MetricIdentifier Metric; /*`json:"metric" protobuf:"bytes,1,name=metric"`*/
    public MetricValueStatus Current; /*`json:"current" protobuf:"bytes,2,name=current"`*/
}

partial struct MetricValueStatus {
    public ж<resource.Quantity> Value; /*`json:"value,omitempty" protobuf:"bytes,1,opt,name=value"`*/
    public ж<resource.Quantity> AverageValue; /*`json:"averageValue,omitempty" protobuf:"bytes,2,opt,name=averageValue"`*/
    public ж<int32> AverageUtilization; /*`json:"averageUtilization,omitempty" protobuf:"bytes,3,opt,name=averageUtilization"`*/
}

partial struct HorizontalPodAutoscalerList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<HorizontalPodAutoscaler> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

} // end v2_package
