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

using ꓸꓸꓸжMetricSpecApplyConfiguration = variadic<ж<v2_package.MetricSpecApplyConfiguration>>;

partial class v2_package {

partial struct HorizontalPodAutoscalerSpecApplyConfiguration {
    public ж<CrossVersionObjectReferenceApplyConfiguration> ScaleTargetRef; /*`json:"scaleTargetRef,omitempty"`*/
    public ж<int32> MinReplicas; /*`json:"minReplicas,omitempty"`*/
    public ж<int32> MaxReplicas; /*`json:"maxReplicas,omitempty"`*/
    public slice<MetricSpecApplyConfiguration> Metrics; /*`json:"metrics,omitempty"`*/
    public ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> Behavior; /*`json:"behavior,omitempty"`*/
}

public static ж<HorizontalPodAutoscalerSpecApplyConfiguration> HorizontalPodAutoscalerSpec() {
    return Ꮡ(new HorizontalPodAutoscalerSpecApplyConfiguration());
}

internal static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithScaleTargetRef⁔(/*this*/ ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ScaleTargetRef = value;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMinReplicas⁔(/*this*/ ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMaxReplicas⁔(/*this*/ ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MaxReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithMetrics⁔(/*this*/ ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжMetricSpecApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithMetrics");
        }
        b.Metrics = append(b.Metrics, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerSpecApplyConfiguration> WithBehavior⁔(/*this*/ ж<HorizontalPodAutoscalerSpecApplyConfiguration> Ꮡb, ж<HorizontalPodAutoscalerBehaviorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Behavior = value;
    return Ꮡb;
}

} // end v2_package
