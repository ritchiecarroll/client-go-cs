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

namespace go.k8s.io.api.autoscaling;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v2_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerResourceMetricSource> Ꮡin, ж<ContainerResourceMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<ContainerResourceMetricSource> DeepCopy⁔(/*this*/ ж<ContainerResourceMetricSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerResourceMetricSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerResourceMetricStatus> Ꮡin, ж<ContainerResourceMetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑCurrent.DeepCopyInto(Ꮡout.ᏑCurrent);
    return;
}

internal static ж<ContainerResourceMetricStatus> DeepCopy⁔(/*this*/ ж<ContainerResourceMetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ContainerResourceMetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref CrossVersionObjectReference @in, ж<CrossVersionObjectReference> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<CrossVersionObjectReference> DeepCopy⁔(/*this*/ ж<CrossVersionObjectReference> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<CrossVersionObjectReference>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExternalMetricSource> Ꮡin, ж<ExternalMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<ExternalMetricSource> DeepCopy⁔(/*this*/ ж<ExternalMetricSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalMetricSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ExternalMetricStatus> Ꮡin, ж<ExternalMetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    Ꮡin.ᏑCurrent.DeepCopyInto(Ꮡout.ᏑCurrent);
    return;
}

internal static ж<ExternalMetricStatus> DeepCopy⁔(/*this*/ ж<ExternalMetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ExternalMetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref HPAScalingPolicy @in, ж<HPAScalingPolicy> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<HPAScalingPolicy> DeepCopy⁔(/*this*/ ж<HPAScalingPolicy> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HPAScalingPolicy>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HPAScalingRules> Ꮡin, ж<HPAScalingRules> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.StabilizationWindowSeconds != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑStabilizationWindowSeconds, Ꮡout.ᏑStabilizationWindowSeconds);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.SelectPolicy != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑSelectPolicy, Ꮡout.ᏑSelectPolicy);
        outΔ2.ValueSlot = @new<ScalingPolicySelect>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
    }
    if (@in.Policies != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑPolicies, Ꮡout.ᏑPolicies);
        outΔ3.ValueSlot = new slice<HPAScalingPolicy>(len(inΔ3.ValueSlot));
        copy(outΔ3.ValueSlot, inΔ3.ValueSlot);
    }
    if (@in.Tolerance != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑTolerance, Ꮡout.ᏑTolerance);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ4.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ4.ValueSlot = Ꮡx;
    }
    return;
}

internal static ж<HPAScalingRules> DeepCopy⁔(/*this*/ ж<HPAScalingRules> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HPAScalingRules>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscaler> Ꮡin, ж<HorizontalPodAutoscaler> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    Ꮡin.ᏑSpec.DeepCopyInto(Ꮡout.ᏑSpec);
    Ꮡin.ᏑStatus.DeepCopyInto(Ꮡout.ᏑStatus);
    return;
}

internal static ж<HorizontalPodAutoscaler> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscaler> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscaler>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<HorizontalPodAutoscaler> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new HorizontalPodAutoscalerжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscalerBehavior> Ꮡin, ж<HorizontalPodAutoscalerBehavior> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ScaleUp != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑScaleUp, Ꮡout.ᏑScaleUp);
        outΔ1.ValueSlot = @new<HPAScalingRules>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.ScaleDown != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑScaleDown, Ꮡout.ᏑScaleDown);
        outΔ2.ValueSlot = @new<HPAScalingRules>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    return;
}

internal static ж<HorizontalPodAutoscalerBehavior> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscalerBehavior> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscalerBehavior>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscalerCondition> Ꮡin, ж<HorizontalPodAutoscalerCondition> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @in.LastTransitionTime.DeepCopyInto(Ꮡout.ᏑLastTransitionTime);
    if (@in.ObservedGeneration != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑObservedGeneration, Ꮡout.ᏑObservedGeneration);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    return;
}

internal static ж<HorizontalPodAutoscalerCondition> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscalerCondition> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscalerCondition>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscalerList> Ꮡin, ж<HorizontalPodAutoscalerList> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑListMeta.DeepCopyInto(Ꮡout.ᏑListMeta);
    if (@in.Items != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑItems, Ꮡout.ᏑItems);
        outΔ1.ValueSlot = new slice<HorizontalPodAutoscaler>(len(inΔ1.ValueSlot), () => new(nil));
        foreach (var i in range(len(inΔ1.ValueSlot))) {
            Ꮡ((inΔ1.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ1.ValueSlot), i));
        }
    }
    return;
}

internal static ж<HorizontalPodAutoscalerList> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscalerList> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscalerList>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<HorizontalPodAutoscalerList> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new HorizontalPodAutoscalerListжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscalerSpec> Ꮡin, ж<HorizontalPodAutoscalerSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.ScaleTargetRef = @in.ScaleTargetRef;
    if (@in.MinReplicas != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMinReplicas, Ꮡout.ᏑMinReplicas);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.Metrics != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑMetrics, Ꮡout.ᏑMetrics);
        outΔ2.ValueSlot = new slice<MetricSpec>(len(inΔ2.ValueSlot));
        foreach (var i in range(len(inΔ2.ValueSlot))) {
            Ꮡ((inΔ2.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ2.ValueSlot), i));
        }
    }
    if (@in.Behavior != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑBehavior, Ꮡout.ᏑBehavior);
        outΔ3.ValueSlot = @new<HorizontalPodAutoscalerBehavior>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    return;
}

internal static ж<HorizontalPodAutoscalerSpec> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscalerSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscalerSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<HorizontalPodAutoscalerStatus> Ꮡin, ж<HorizontalPodAutoscalerStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.ObservedGeneration != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑObservedGeneration, Ꮡout.ᏑObservedGeneration);
        outΔ1.ValueSlot = @new<int64>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.LastScaleTime != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑLastScaleTime, Ꮡout.ᏑLastScaleTime);
        outΔ2.ValueSlot = (inΔ2.ValueSlot).DeepCopy();
    }
    if (@in.CurrentMetrics != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCurrentMetrics, Ꮡout.ᏑCurrentMetrics);
        outΔ3.ValueSlot = new slice<MetricStatus>(len(inΔ3.ValueSlot));
        foreach (var i in range(len(inΔ3.ValueSlot))) {
            Ꮡ((inΔ3.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ3.ValueSlot), i));
        }
    }
    if (@in.Conditions != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑConditions, Ꮡout.ᏑConditions);
        outΔ4.ValueSlot = new slice<HorizontalPodAutoscalerCondition>(len(inΔ4.ValueSlot), () => new());
        foreach (var i in range(len(inΔ4.ValueSlot))) {
            Ꮡ((inΔ4.ValueSlot), i).DeepCopyInto(Ꮡ((outΔ4.ValueSlot), i));
        }
    }
    return;
}

internal static ж<HorizontalPodAutoscalerStatus> DeepCopy⁔(/*this*/ ж<HorizontalPodAutoscalerStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<HorizontalPodAutoscalerStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MetricIdentifier> Ꮡin, ж<MetricIdentifier> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<v1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    return;
}

internal static ж<MetricIdentifier> DeepCopy⁔(/*this*/ ж<MetricIdentifier> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MetricIdentifier>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MetricSpec> Ꮡin, ж<MetricSpec> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Object != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑObject, Ꮡout.ᏑObject);
        outΔ1.ValueSlot = @new<ObjectMetricSource>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Pods != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPods, Ꮡout.ᏑPods);
        outΔ2.ValueSlot = @new<PodsMetricSource>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Resource != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResource, Ꮡout.ᏑResource);
        outΔ3.ValueSlot = @new<ResourceMetricSource>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.ContainerResource != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑContainerResource, Ꮡout.ᏑContainerResource);
        outΔ4.ValueSlot = @new<ContainerResourceMetricSource>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.External != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑExternal, Ꮡout.ᏑExternal);
        outΔ5.ValueSlot = @new<ExternalMetricSource>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    return;
}

internal static ж<MetricSpec> DeepCopy⁔(/*this*/ ж<MetricSpec> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MetricSpec>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MetricStatus> Ꮡin, ж<MetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Object != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑObject, Ꮡout.ᏑObject);
        outΔ1.ValueSlot = @new<ObjectMetricStatus>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.Pods != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑPods, Ꮡout.ᏑPods);
        outΔ2.ValueSlot = @new<PodsMetricStatus>();
        (inΔ2.ValueSlot).DeepCopyInto(outΔ2.ValueSlot);
    }
    if (@in.Resource != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑResource, Ꮡout.ᏑResource);
        outΔ3.ValueSlot = @new<ResourceMetricStatus>();
        (inΔ3.ValueSlot).DeepCopyInto(outΔ3.ValueSlot);
    }
    if (@in.ContainerResource != nil) {
        var (inΔ4, outΔ4) = (Ꮡin.ᏑContainerResource, Ꮡout.ᏑContainerResource);
        outΔ4.ValueSlot = @new<ContainerResourceMetricStatus>();
        (inΔ4.ValueSlot).DeepCopyInto(outΔ4.ValueSlot);
    }
    if (@in.External != nil) {
        var (inΔ5, outΔ5) = (Ꮡin.ᏑExternal, Ꮡout.ᏑExternal);
        outΔ5.ValueSlot = @new<ExternalMetricStatus>();
        (inΔ5.ValueSlot).DeepCopyInto(outΔ5.ValueSlot);
    }
    return;
}

internal static ж<MetricStatus> DeepCopy⁔(/*this*/ ж<MetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MetricTarget> Ꮡin, ж<MetricTarget> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Value != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.of(MetricTarget.ᏑValue), Ꮡout.of(MetricTarget.ᏑValue));
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.AverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAverageValue, Ꮡout.ᏑAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.AverageUtilization != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAverageUtilization, Ꮡout.ᏑAverageUtilization);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<MetricTarget> DeepCopy⁔(/*this*/ ж<MetricTarget> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MetricTarget>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<MetricValueStatus> Ꮡin, ж<MetricValueStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.Value != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.of(MetricValueStatus.ᏑValue), Ꮡout.of(MetricValueStatus.ᏑValue));
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ1.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ1.ValueSlot = Ꮡx;
    }
    if (@in.AverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAverageValue, Ꮡout.ᏑAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.AverageUtilization != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑAverageUtilization, Ꮡout.ᏑAverageUtilization);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
    }
    return;
}

internal static ж<MetricValueStatus> DeepCopy⁔(/*this*/ ж<MetricValueStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<MetricValueStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectMetricSource> Ꮡin, ж<ObjectMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.DescribedObject = @in.DescribedObject;
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    return;
}

internal static ж<ObjectMetricSource> DeepCopy⁔(/*this*/ ж<ObjectMetricSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectMetricSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectMetricStatus> Ꮡin, ж<ObjectMetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    Ꮡin.ᏑCurrent.DeepCopyInto(Ꮡout.ᏑCurrent);
    @out.DescribedObject = @in.DescribedObject;
    return;
}

internal static ж<ObjectMetricStatus> DeepCopy⁔(/*this*/ ж<ObjectMetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ObjectMetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodsMetricSource> Ꮡin, ж<PodsMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<PodsMetricSource> DeepCopy⁔(/*this*/ ж<PodsMetricSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodsMetricSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<PodsMetricStatus> Ꮡin, ж<PodsMetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑMetric.DeepCopyInto(Ꮡout.ᏑMetric);
    Ꮡin.ᏑCurrent.DeepCopyInto(Ꮡout.ᏑCurrent);
    return;
}

internal static ж<PodsMetricStatus> DeepCopy⁔(/*this*/ ж<PodsMetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<PodsMetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceMetricSource> Ꮡin, ж<ResourceMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑTarget.DeepCopyInto(Ꮡout.ᏑTarget);
    return;
}

internal static ж<ResourceMetricSource> DeepCopy⁔(/*this*/ ж<ResourceMetricSource> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceMetricSource>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ж<ResourceMetricStatus> Ꮡin, ж<ResourceMetricStatus> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    Ꮡin.ᏑCurrent.DeepCopyInto(Ꮡout.ᏑCurrent);
    return;
}

internal static ж<ResourceMetricStatus> DeepCopy⁔(/*this*/ ж<ResourceMetricStatus> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ResourceMetricStatus>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

} // end v2_package
