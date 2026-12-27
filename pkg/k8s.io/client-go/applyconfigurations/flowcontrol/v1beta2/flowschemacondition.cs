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

namespace go.k8s.io.client_go.applyconfigurations.flowcontrol;

using flowcontrolv1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta2 = global::go.k8s.io.api.flowcontrol.v1beta2_package;

partial class v1beta2_package {

partial struct FlowSchemaConditionApplyConfiguration {
    public ж<flowcontrolv1beta2.FlowSchemaConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<flowcontrolv1beta2.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<v1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<FlowSchemaConditionApplyConfiguration> FlowSchemaCondition() {
    return Ꮡ(new FlowSchemaConditionApplyConfiguration());
}

internal static ж<FlowSchemaConditionApplyConfiguration> WithType⁔(/*this*/ ж<FlowSchemaConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.FlowSchemaConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlowSchemaConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<FlowSchemaConditionApplyConfiguration> Ꮡb, flowcontrolv1beta2.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlowSchemaConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<FlowSchemaConditionApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlowSchemaConditionApplyConfiguration> WithReason⁔(/*this*/ ж<FlowSchemaConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<FlowSchemaConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<FlowSchemaConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
