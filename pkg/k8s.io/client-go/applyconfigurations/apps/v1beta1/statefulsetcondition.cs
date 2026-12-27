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

namespace go.k8s.io.client_go.applyconfigurations.apps;

using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;

partial class v1beta1_package {

partial struct StatefulSetConditionApplyConfiguration {
    public ж<appsv1beta1.StatefulSetConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<v1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<StatefulSetConditionApplyConfiguration> StatefulSetCondition() {
    return Ꮡ(new StatefulSetConditionApplyConfiguration());
}

internal static ж<StatefulSetConditionApplyConfiguration> WithType⁔(/*this*/ ж<StatefulSetConditionApplyConfiguration> Ꮡb, appsv1beta1.StatefulSetConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<StatefulSetConditionApplyConfiguration> Ꮡb, v1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<StatefulSetConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetConditionApplyConfiguration> WithReason⁔(/*this*/ ж<StatefulSetConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<StatefulSetConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
