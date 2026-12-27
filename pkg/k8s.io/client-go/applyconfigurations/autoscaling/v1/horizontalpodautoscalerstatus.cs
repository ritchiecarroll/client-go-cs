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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct HorizontalPodAutoscalerStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<metav1.Time> LastScaleTime; /*`json:"lastScaleTime,omitempty"`*/
    public ж<int32> CurrentReplicas; /*`json:"currentReplicas,omitempty"`*/
    public ж<int32> DesiredReplicas; /*`json:"desiredReplicas,omitempty"`*/
    public ж<int32> CurrentCPUUtilizationPercentage; /*`json:"currentCPUUtilizationPercentage,omitempty"`*/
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

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithLastScaleTime⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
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

internal static ж<HorizontalPodAutoscalerStatusApplyConfiguration> WithCurrentCPUUtilizationPercentage⁔(/*this*/ ж<HorizontalPodAutoscalerStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentCPUUtilizationPercentage = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
