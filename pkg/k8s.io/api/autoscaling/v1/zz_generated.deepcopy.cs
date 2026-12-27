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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using runtime = global::go.k8s.io.apimachinery.pkg.runtime_package;
using global::go.k8s.io.apimachinery.pkg.api;
using global::go.k8s.io.apimachinery.pkg.apis.meta;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

internal static void DeepCopyInto⁔(/*this*/ ж<ContainerResourceMetricSource> Ꮡin, ж<ContainerResourceMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    if (@in.TargetAverageUtilization != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTargetAverageUtilization, Ꮡout.ᏑTargetAverageUtilization);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.TargetAverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTargetAverageValue, Ꮡout.ᏑTargetAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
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
    if (@in.CurrentAverageUtilization != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCurrentAverageUtilization, Ꮡout.ᏑCurrentAverageUtilization);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    @out.CurrentAverageValue = @in.CurrentAverageValue.DeepCopy();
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
    if (@in.MetricSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMetricSelector, Ꮡout.ᏑMetricSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.TargetValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTargetValue, Ꮡout.ᏑTargetValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
    if (@in.TargetAverageValue != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑTargetAverageValue, Ꮡout.ᏑTargetAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ3.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ3.ValueSlot = Ꮡx;
    }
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
    if (@in.MetricSelector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑMetricSelector, Ꮡout.ᏑMetricSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    @out.CurrentValue = @in.CurrentValue.DeepCopy();
    if (@in.CurrentAverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑCurrentAverageValue, Ꮡout.ᏑCurrentAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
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
    if (@in.TargetCPUUtilizationPercentage != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTargetCPUUtilizationPercentage, Ꮡout.ᏑTargetCPUUtilizationPercentage);
        outΔ2.ValueSlot = @new<int32>();
        (outΔ2.ValueSlot).Value = (inΔ2.ValueSlot).Value;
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
    if (@in.CurrentCPUUtilizationPercentage != nil) {
        var (inΔ3, outΔ3) = (Ꮡin.ᏑCurrentCPUUtilizationPercentage, Ꮡout.ᏑCurrentCPUUtilizationPercentage);
        outΔ3.ValueSlot = @new<int32>();
        (outΔ3.ValueSlot).Value = (inΔ3.ValueSlot).Value;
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

internal static void DeepCopyInto⁔(/*this*/ ж<ObjectMetricSource> Ꮡin, ж<ObjectMetricSource> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.Target = @in.Target;
    @out.TargetValue = @in.TargetValue.DeepCopy();
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.AverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAverageValue, Ꮡout.ᏑAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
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
    @out.Target = @in.Target;
    @out.CurrentValue = @in.CurrentValue.DeepCopy();
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
    if (@in.AverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑAverageValue, Ꮡout.ᏑAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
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
    @out.TargetAverageValue = @in.TargetAverageValue.DeepCopy();
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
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
    @out.CurrentAverageValue = @in.CurrentAverageValue.DeepCopy();
    if (@in.Selector != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑSelector, Ꮡout.ᏑSelector);
        outΔ1.ValueSlot = @new<metav1.LabelSelector>();
        (inΔ1.ValueSlot).DeepCopyInto(outΔ1.ValueSlot);
    }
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
    if (@in.TargetAverageUtilization != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑTargetAverageUtilization, Ꮡout.ᏑTargetAverageUtilization);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    if (@in.TargetAverageValue != nil) {
        var (inΔ2, outΔ2) = (Ꮡin.ᏑTargetAverageValue, Ꮡout.ᏑTargetAverageValue);
        ref var x = ref heap<k8s.io.apimachinery.pkg.api.resource_package.Quantity>((inΔ2.ValueSlot).DeepCopy(), out var Ꮡx);
        outΔ2.ValueSlot = Ꮡx;
    }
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
    if (@in.CurrentAverageUtilization != nil) {
        var (inΔ1, outΔ1) = (Ꮡin.ᏑCurrentAverageUtilization, Ꮡout.ᏑCurrentAverageUtilization);
        outΔ1.ValueSlot = @new<int32>();
        (outΔ1.ValueSlot).Value = (inΔ1.ValueSlot).Value;
    }
    @out.CurrentAverageValue = @in.CurrentAverageValue.DeepCopy();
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

internal static void DeepCopyInto⁔(/*this*/ ж<Scale> Ꮡin, ж<Scale> Ꮡout) {
    ref var @in = ref Ꮡin.DerefOrNull();
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    @out.TypeMeta = @in.TypeMeta;
    Ꮡin.ᏑObjectMeta.DeepCopyInto(Ꮡout.ᏑObjectMeta);
    @out.Spec = @in.Spec;
    @out.Status = @in.Status;
    return;
}

internal static ж<Scale> DeepCopy⁔(/*this*/ ж<Scale> Ꮡin) {
    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<Scale>();
    Ꮡin.DeepCopyInto(@out);
    return @out;
}

internal static runtime.Object DeepCopyObject⁔(/*this*/ ж<Scale> Ꮡin) {
    var c = Ꮡin.DeepCopy(); if (c != nil) {
        return new ScaleжObject(c);
    }
    return default;
}

internal static void DeepCopyInto⁔(/*this*/ ref ScaleSpec @in, ж<ScaleSpec> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ScaleSpec> DeepCopy⁔(/*this*/ ж<ScaleSpec> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleSpec>();
    @in.DeepCopyInto(@out);
    return @out;
}

internal static void DeepCopyInto⁔(/*this*/ ref ScaleStatus @in, ж<ScaleStatus> Ꮡout) {
    ref var @out = ref Ꮡout.DerefOrNull();

    @out = @in;
    return;
}

internal static ж<ScaleStatus> DeepCopy⁔(/*this*/ ж<ScaleStatus> Ꮡin) {
    ref var @in = ref Ꮡin.DerefOrNull();

    if (Ꮡin == nil) {
        return default;
    }
    var @out = @new<ScaleStatus>();
    @in.DeepCopyInto(@out);
    return @out;
}

} // end v1_package
