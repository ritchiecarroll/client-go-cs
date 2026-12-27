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

namespace go.k8s.io.client_go.applyconfigurations.core;

using corev1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct PodConditionApplyConfiguration {
    public ж<corev1.PodConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<corev1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<metav1.Time> LastProbeTime; /*`json:"lastProbeTime,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<PodConditionApplyConfiguration> PodCondition() {
    return Ꮡ(new PodConditionApplyConfiguration());
}

internal static ж<PodConditionApplyConfiguration> WithType⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, corev1.PodConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithLastProbeTime⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastProbeTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithReason⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<PodConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
