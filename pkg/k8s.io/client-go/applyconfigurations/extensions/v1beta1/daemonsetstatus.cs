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

using ꓸꓸꓸжDaemonSetConditionApplyConfiguration = variadic<ж<v1beta1_package.DaemonSetConditionApplyConfiguration>>;

partial class v1beta1_package {

partial struct DaemonSetStatusApplyConfiguration {
    public ж<int32> CurrentNumberScheduled; /*`json:"currentNumberScheduled,omitempty"`*/
    public ж<int32> NumberMisscheduled; /*`json:"numberMisscheduled,omitempty"`*/
    public ж<int32> DesiredNumberScheduled; /*`json:"desiredNumberScheduled,omitempty"`*/
    public ж<int32> NumberReady; /*`json:"numberReady,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<int32> UpdatedNumberScheduled; /*`json:"updatedNumberScheduled,omitempty"`*/
    public ж<int32> NumberAvailable; /*`json:"numberAvailable,omitempty"`*/
    public ж<int32> NumberUnavailable; /*`json:"numberUnavailable,omitempty"`*/
    public ж<int32> CollisionCount; /*`json:"collisionCount,omitempty"`*/
    public slice<DaemonSetConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<DaemonSetStatusApplyConfiguration> DaemonSetStatus() {
    return Ꮡ(new DaemonSetStatusApplyConfiguration());
}

internal static ж<DaemonSetStatusApplyConfiguration> WithCurrentNumberScheduled⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentNumberScheduled = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithNumberMisscheduled⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NumberMisscheduled = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithDesiredNumberScheduled⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DesiredNumberScheduled = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithNumberReady⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NumberReady = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithUpdatedNumberScheduled⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UpdatedNumberScheduled = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithNumberAvailable⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NumberAvailable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithNumberUnavailable⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NumberUnavailable = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithCollisionCount⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CollisionCount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DaemonSetStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<DaemonSetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжDaemonSetConditionApplyConfiguration valuesʗp) {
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
