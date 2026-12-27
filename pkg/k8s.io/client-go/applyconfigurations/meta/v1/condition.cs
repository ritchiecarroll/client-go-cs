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

namespace go.k8s.io.client_go.applyconfigurations.meta;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ConditionApplyConfiguration {
    public ж<@string> Type; /*`json:"type,omitempty"`*/
    public ж<metav1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<ConditionApplyConfiguration> Condition() {
    return Ꮡ(new ConditionApplyConfiguration());
}

internal static ж<ConditionApplyConfiguration> WithType⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, metav1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConditionApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConditionApplyConfiguration> WithReason⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<ConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
