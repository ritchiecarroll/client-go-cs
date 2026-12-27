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

using ꓸꓸꓸжStatefulSetConditionApplyConfiguration = variadic<ж<v1beta1_package.StatefulSetConditionApplyConfiguration>>;

partial class v1beta1_package {

partial struct StatefulSetStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<int32> Replicas; /*`json:"replicas,omitempty"`*/
    public ж<int32> ReadyReplicas; /*`json:"readyReplicas,omitempty"`*/
    public ж<int32> CurrentReplicas; /*`json:"currentReplicas,omitempty"`*/
    public ж<int32> UpdatedReplicas; /*`json:"updatedReplicas,omitempty"`*/
    public ж<@string> CurrentRevision; /*`json:"currentRevision,omitempty"`*/
    public ж<@string> UpdateRevision; /*`json:"updateRevision,omitempty"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty"`*/
    public slice<StatefulSetConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<int32> AvailableReplicas; /*`json:"availableReplicas,omitempty"`*/
}

public static ж<StatefulSetStatusApplyConfiguration> StatefulSetStatus() {
    return Ꮡ(new StatefulSetStatusApplyConfiguration());
}

internal static ж<StatefulSetStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithReplicas⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Replicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithReadyReplicas⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ReadyReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithCurrentReplicas⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithUpdatedReplicas⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UpdatedReplicas = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithCurrentRevision⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentRevision = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithUpdateRevision⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UpdateRevision = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithCollisionCount⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CollisionCount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжStatefulSetConditionApplyConfiguration valuesʗp) {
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

internal static ж<StatefulSetStatusApplyConfiguration> WithAvailableReplicas⁔(/*this*/ ж<StatefulSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AvailableReplicas = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
