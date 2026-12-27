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

namespace go.k8s.io.client_go.applyconfigurations.extensions;

using v1 = global::go.k8s.io.api.core.v1_package;
using extensionsv1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.extensions.v1beta1_package;

partial class v1beta1_package {

partial struct DeploymentConditionApplyConfiguration {
    public ж<extensionsv1beta1.DeploymentConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<v1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<metav1.Time> LastUpdateTime; /*`json:"lastUpdateTime,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<DeploymentConditionApplyConfiguration> DeploymentCondition() {
    return Ꮡ(new DeploymentConditionApplyConfiguration());
}

internal static ж<DeploymentConditionApplyConfiguration> WithType⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, extensionsv1beta1.DeploymentConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, v1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentConditionApplyConfiguration> WithLastUpdateTime⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastUpdateTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentConditionApplyConfiguration> WithReason⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<DeploymentConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
