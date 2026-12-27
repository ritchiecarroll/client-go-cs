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

using corev1 = global::go.k8s.io.client_go.applyconfigurations.core.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;

partial class v1beta1_package {

partial struct DeploymentSpecApplyConfiguration {
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<v1.LabelSelectorApplyConfiguration> Selector; /*`json:"selector,omitempty"`*/
    public ж<corev1.PodTemplateSpecApplyConfiguration> Template; /*`json:"template,omitempty"`*/
    public ж<DeploymentStrategyApplyConfiguration> Strategy; /*`json:"strategy,omitempty"`*/
    public ж<int32> MinReadySeconds; /*`json:"minReadySeconds,omitempty"`*/
    public ж<int32> RevisionHistoryLimit; /*`json:"revisionHistoryLimit,omitempty"`*/
    public ж<bool> Paused; /*`json:"paused,omitempty"`*/
    public ж<RollbackConfigApplyConfiguration> RollbackTo; /*`json:"rollbackTo,omitempty"`*/
    public ж<int32> ProgressDeadlineSeconds; /*`json:"progressDeadlineSeconds,omitempty"`*/
}

public static ж<DeploymentSpecApplyConfiguration> DeploymentSpec() {
    return Ꮡ(new DeploymentSpecApplyConfiguration());
}

internal static ж<DeploymentSpecApplyConfiguration> WithReplicas⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithSelector⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<v1.LabelSelectorApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Selector = value;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithTemplate⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<corev1.PodTemplateSpecApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Template = value;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithStrategy⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<DeploymentStrategyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Strategy = value;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithMinReadySeconds⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.MinReadySeconds = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithRevisionHistoryLimit⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RevisionHistoryLimit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithPaused⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Paused = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithRollbackTo⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, ж<RollbackConfigApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.RollbackTo = value;
    return Ꮡb;
}

internal static ж<DeploymentSpecApplyConfiguration> WithProgressDeadlineSeconds⁔(/*this*/ ж<DeploymentSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ProgressDeadlineSeconds = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
