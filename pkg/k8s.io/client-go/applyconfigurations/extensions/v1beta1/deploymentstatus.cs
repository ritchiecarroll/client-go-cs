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

using ꓸꓸꓸжDeploymentConditionApplyConfiguration = variadic<ж<v1beta1_package.DeploymentConditionApplyConfiguration>>;

partial class v1beta1_package {

partial struct DeploymentStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<int32> UpdatedReplicas; /*`json:"updatedReplicas,omitempty"`*/
    public ж<int32> ReadyReplicas; /*`json:"readyReplicas,omitempty"`*/
    public ж<int32> AvailableReplicas; /*`json:"availableReplicas,omitempty"`*/
    public ж<int32> UnavailableReplicas; /*`json:"unavailableReplicas,omitempty"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty"`*/
    public slice<DeploymentConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty"`*/
}

public static ж<DeploymentStatusApplyConfiguration> DeploymentStatus() {
    return Ꮡ(new DeploymentStatusApplyConfiguration());
}

internal static ж<DeploymentStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithUpdatedReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UpdatedReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithReadyReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadyReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithAvailableReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AvailableReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithUnavailableReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UnavailableReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithTerminatingReplicas⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminatingReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeploymentConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeploymentStatusApplyConfiguration> WithCollisionCount⁔(/*this*/ ж<DeploymentStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CollisionCount = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
