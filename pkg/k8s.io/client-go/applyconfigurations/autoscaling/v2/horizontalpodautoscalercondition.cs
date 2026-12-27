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

using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;

partial class v2_package {

partial struct HorizontalPodAutoscalerConditionApplyConfiguration {
    public ж<autoscalingv2.HorizontalPodAutoscalerConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<v1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
}

public static ж<HorizontalPodAutoscalerConditionApplyConfiguration> HorizontalPodAutoscalerCondition() {
    return Ꮡ(new HorizontalPodAutoscalerConditionApplyConfiguration());
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithType⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, autoscalingv2.HorizontalPodAutoscalerConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, v1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithReason⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<HorizontalPodAutoscalerConditionApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<HorizontalPodAutoscalerConditionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

} // end v2_package
