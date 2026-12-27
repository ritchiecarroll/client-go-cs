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

using ꓸꓸꓸжReplicaSetConditionApplyConfiguration = variadic<ж<v1beta1_package.ReplicaSetConditionApplyConfiguration>>;

partial class v1beta1_package {

partial struct ReplicaSetStatusApplyConfiguration {
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<int32> FullyLabeledReplicas; /*`json:"fullyLabeledReplicas,omitempty"`*/
    public ж<int32> ReadyReplicas; /*`json:"readyReplicas,omitempty"`*/
    public ж<int32> AvailableReplicas; /*`json:"availableReplicas,omitempty"`*/
    public ж<int32> TerminatingReplicas; /*`json:"terminatingReplicas,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public slice<ReplicaSetConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<ReplicaSetStatusApplyConfiguration> ReplicaSetStatus() {
    return Ꮡ(new ReplicaSetStatusApplyConfiguration());
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithReplicas⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithFullyLabeledReplicas⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FullyLabeledReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithReadyReplicas⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadyReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithAvailableReplicas⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AvailableReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithTerminatingReplicas⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TerminatingReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ReplicaSetStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<ReplicaSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжReplicaSetConditionApplyConfiguration valuesʗp) {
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

} // end v1beta1_package
