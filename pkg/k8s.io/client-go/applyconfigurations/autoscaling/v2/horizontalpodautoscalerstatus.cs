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

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using ꓸꓸꓸжHorizontalPodAutoscalerConditionApplyConfiguration = variadic<ж<v2_package.HorizontalPodAutoscalerConditionApplyConfiguration>>;
using ꓸꓸꓸжMetricStatusApplyConfiguration = variadic<ж<v2_package.MetricStatusApplyConfiguration>>;

partial class v2_package {

partial struct HorizontalPodAutoscalerStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<v1.Time> LastScaleTime; /*`json:"lastScaleTime,omitempty"`*/
    public ж<int32> CurrentReplicas; /*`json:"currentReplicas,omitempty"`*/
    public ж<int32> DesiredReplicas; /*`json:"desiredReplicas,omitempty"`*/
    public slice<MetricStatusApplyConfiguration> CurrentMetrics; /*`json:"currentMetrics,omitempty"`*/
    public slice<HorizontalPodAutoscalerConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<HorizontalPodAutoscalerStatusApplyConfiguration> HorizontalPodAutoscalerStatus() {
    return Ꮡ(new HorizontalPodAutoscalerStatusApplyConfiguration());
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithLastScaleTime⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastScaleTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentReplicas⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithDesiredReplicas⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DesiredReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentMetrics⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжMetricStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithCurrentMetrics");
        }
        b.CurrentMetrics = append(b.CurrentMetrics, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжHorizontalPodAutoscalerConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v2_package
