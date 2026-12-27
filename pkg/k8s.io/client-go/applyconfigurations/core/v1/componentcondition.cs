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
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct ComponentConditionApplyConfiguration {
    public ж<corev1.ComponentConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<corev1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<@string> Error; /*`json:"error,omitempty"`*/
}

public static ж<ComponentConditionApplyConfiguration> ComponentCondition() {
    return Ꮡ(new ComponentConditionApplyConfiguration());
}

internal static ж<ComponentConditionApplyConfiguration> WithType⁔(/*this*/ ж<ComponentConditionApplyConfiguration> Ꮡb, corev1.ComponentConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ComponentConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<ComponentConditionApplyConfiguration> Ꮡb, corev1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ComponentConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<ComponentConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ComponentConditionApplyConfiguration> WithError⁔(/*this*/ ж<ComponentConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Error = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
