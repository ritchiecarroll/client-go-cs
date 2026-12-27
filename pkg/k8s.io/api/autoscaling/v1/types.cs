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

namespace go.k8s.io.api.autoscaling;

using v1 = global::go.k8s.io.api.core.v1_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using global::go.k8s.io.apimachinery.pkg.api;

partial class v1_package {

partial struct CrossVersionObjectReference {
    public @string Kind; /*`json:"kind" protobuf:"bytes,1,opt,name=kind"`*/
    public @string Name; /*`json:"name" protobuf:"bytes,2,opt,name=name"`*/
    public @string APIVersion; /*`json:"apiVersion,omitempty" protobuf:"bytes,3,opt,name=apiVersion"`*/
}

partial struct HorizontalPodAutoscalerSpec {
    public CrossVersionObjectReference ScaleTargetRef; /*`json:"scaleTargetRef" protobuf:"bytes,1,opt,name=scaleTargetRef"`*/
    public ж<int32> MinReplicas; /*`json:"minReplicas,omitempty" protobuf:"varint,2,opt,name=minReplicas"`*/
    public int32 MaxReplicas; /*`json:"maxReplicas" protobuf:"varint,3,opt,name=maxReplicas"`*/
    public ж<int32> TargetCPUUtilizationPercentage; /*`json:"targetCPUUtilizationPercentage,omitempty" protobuf:"varint,4,opt,name=targetCPUUtilizationPercentage"`*/
}

partial struct HorizontalPodAutoscalerStatus {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty" protobuf:"varint,1,opt,name=observedGeneration"`*/
    public ж<metav1.Time> LastScaleTime; /*`json:"lastScaleTime,omitempty" protobuf:"bytes,2,opt,name=lastScaleTime"`*/
    public int32 CurrentReplicas; /*`json:"currentReplicas" protobuf:"varint,3,opt,name=currentReplicas"`*/
    public int32 DesiredReplicas; /*`json:"desiredReplicas" protobuf:"varint,4,opt,name=desiredReplicas"`*/
    public ж<int32> CurrentCPUUtilizationPercentage; /*`json:"currentCPUUtilizationPercentage,omitempty" protobuf:"varint,5,opt,name=currentCPUUtilizationPercentage"`*/
}

partial struct HorizontalPodAutoscaler {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public HorizontalPodAutoscalerSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public HorizontalPodAutoscalerStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct HorizontalPodAutoscalerList {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ListMeta ListMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public slice<HorizontalPodAutoscaler> Items; /*`json:"items" protobuf:"bytes,2,rep,name=items"`*/
}

partial struct Scale {
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.TypeMeta TypeMeta; /*`json:""`*/
    /*embed*/ public global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package.ObjectMeta ObjectMeta; /*`json:"metadata,omitempty" protobuf:"bytes,1,opt,name=metadata"`*/
    public ScaleSpec Spec; /*`json:"spec,omitempty" protobuf:"bytes,2,opt,name=spec"`*/
    public ScaleStatus Status; /*`json:"status,omitempty" protobuf:"bytes,3,opt,name=status"`*/
}

partial struct ScaleSpec {
    public int32 Replicas; /*`json:"replicas,omitempty" protobuf:"varint,1,opt,name=replicas"`*/
}

partial struct ScaleStatus {
    public int32 Replicas; /*`json:"replicas" protobuf:"varint,1,opt,name=replicas"`*/
    public @string Selector; /*`json:"selector,omitempty" protobuf:"bytes,2,opt,name=selector"`*/
}

partial struct MetricSourceType /*@string*/;

public static readonly MetricSourceType ObjectMetricSourceType = "Object"u8;
public static readonly MetricSourceType PodsMetricSourceType = "Pods"u8;
public static readonly MetricSourceType ResourceMetricSourceType = "Resource"u8;
public static readonly MetricSourceType ContainerResourceMetricSourceType = "ContainerResource"u8;
public static readonly MetricSourceType ExternalMetricSourceType = "External"u8;

partial struct MetricSpec {
    public MetricSourceType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public ж<ObjectMetricSource> Object; /*`json:"object,omitempty" protobuf:"bytes,2,opt,name=object"`*/
    public ж<PodsMetricSource> Pods; /*`json:"pods,omitempty" protobuf:"bytes,3,opt,name=pods"`*/
    public ж<ResourceMetricSource> Resource; /*`json:"resource,omitempty" protobuf:"bytes,4,opt,name=resource"`*/
    public ж<ContainerResourceMetricSource> ContainerResource; /*`json:"containerResource,omitempty" protobuf:"bytes,7,opt,name=containerResource"`*/
    public ж<ExternalMetricSource> External; /*`json:"external,omitempty" protobuf:"bytes,5,opt,name=external"`*/
}

partial struct ObjectMetricSource {
    public CrossVersionObjectReference Target; /*`json:"target" protobuf:"bytes,1,name=target"`*/
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,2,name=metricName"`*/
    public resource.Quantity TargetValue; /*`json:"targetValue" protobuf:"bytes,3,name=targetValue"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,4,name=selector"`*/
    public ж<resource.Quantity> AverageValue; /*`json:"averageValue,omitempty" protobuf:"bytes,5,name=averageValue"`*/
}

partial struct PodsMetricSource {
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,1,name=metricName"`*/
    public resource.Quantity TargetAverageValue; /*`json:"targetAverageValue" protobuf:"bytes,2,name=targetAverageValue"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,3,name=selector"`*/
}

partial struct ResourceMetricSource {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<int32> TargetAverageUtilization; /*`json:"targetAverageUtilization,omitempty" protobuf:"varint,2,opt,name=targetAverageUtilization"`*/
    public ж<resource.Quantity> TargetAverageValue; /*`json:"targetAverageValue,omitempty" protobuf:"bytes,3,opt,name=targetAverageValue"`*/
}

partial struct ContainerResourceMetricSource {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<int32> TargetAverageUtilization; /*`json:"targetAverageUtilization,omitempty" protobuf:"varint,2,opt,name=targetAverageUtilization"`*/
    public ж<resource.Quantity> TargetAverageValue; /*`json:"targetAverageValue,omitempty" protobuf:"bytes,3,opt,name=targetAverageValue"`*/
    public @string Container; /*`json:"container" protobuf:"bytes,5,opt,name=container"`*/
}

partial struct ExternalMetricSource {
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,1,name=metricName"`*/
    public ж<metav1.LabelSelector> MetricSelector; /*`json:"metricSelector,omitempty" protobuf:"bytes,2,opt,name=metricSelector"`*/
    public ж<resource.Quantity> TargetValue; /*`json:"targetValue,omitempty" protobuf:"bytes,3,opt,name=targetValue"`*/
    public ж<resource.Quantity> TargetAverageValue; /*`json:"targetAverageValue,omitempty" protobuf:"bytes,4,opt,name=targetAverageValue"`*/
}

partial struct MetricStatus {
    public MetricSourceType Type; /*`json:"type" protobuf:"bytes,1,name=type"`*/
    public ж<ObjectMetricStatus> Object; /*`json:"object,omitempty" protobuf:"bytes,2,opt,name=object"`*/
    public ж<PodsMetricStatus> Pods; /*`json:"pods,omitempty" protobuf:"bytes,3,opt,name=pods"`*/
    public ж<ResourceMetricStatus> Resource; /*`json:"resource,omitempty" protobuf:"bytes,4,opt,name=resource"`*/
    public ж<ContainerResourceMetricStatus> ContainerResource; /*`json:"containerResource,omitempty" protobuf:"bytes,7,opt,name=containerResource"`*/
    public ж<ExternalMetricStatus> External; /*`json:"external,omitempty" protobuf:"bytes,5,opt,name=external"`*/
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

partial struct ObjectMetricStatus {
    public CrossVersionObjectReference Target; /*`json:"target" protobuf:"bytes,1,name=target"`*/
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,2,name=metricName"`*/
    public resource.Quantity CurrentValue; /*`json:"currentValue" protobuf:"bytes,3,name=currentValue"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,4,name=selector"`*/
    public ж<resource.Quantity> AverageValue; /*`json:"averageValue,omitempty" protobuf:"bytes,5,name=averageValue"`*/
}

partial struct PodsMetricStatus {
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,1,name=metricName"`*/
    public resource.Quantity CurrentAverageValue; /*`json:"currentAverageValue" protobuf:"bytes,2,name=currentAverageValue"`*/
    public ж<metav1.LabelSelector> Selector; /*`json:"selector,omitempty" protobuf:"bytes,3,name=selector"`*/
}

partial struct ResourceMetricStatus {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<int32> CurrentAverageUtilization; /*`json:"currentAverageUtilization,omitempty" protobuf:"bytes,2,opt,name=currentAverageUtilization"`*/
    public resource.Quantity CurrentAverageValue; /*`json:"currentAverageValue" protobuf:"bytes,3,name=currentAverageValue"`*/
}

partial struct ContainerResourceMetricStatus {
    public v1.ResourceName Name; /*`json:"name" protobuf:"bytes,1,name=name"`*/
    public ж<int32> CurrentAverageUtilization; /*`json:"currentAverageUtilization,omitempty" protobuf:"bytes,2,opt,name=currentAverageUtilization"`*/
    public resource.Quantity CurrentAverageValue; /*`json:"currentAverageValue" protobuf:"bytes,3,name=currentAverageValue"`*/
    public @string Container; /*`json:"container" protobuf:"bytes,4,opt,name=container"`*/
}

partial struct ExternalMetricStatus {
    public @string MetricName; /*`json:"metricName" protobuf:"bytes,1,name=metricName"`*/
    public ж<metav1.LabelSelector> MetricSelector; /*`json:"metricSelector,omitempty" protobuf:"bytes,2,opt,name=metricSelector"`*/
    public resource.Quantity CurrentValue; /*`json:"currentValue" protobuf:"bytes,3,name=currentValue"`*/
    public ж<resource.Quantity> CurrentAverageValue; /*`json:"currentAverageValue,omitempty" protobuf:"bytes,4,opt,name=currentAverageValue"`*/
}

} // end v1_package
