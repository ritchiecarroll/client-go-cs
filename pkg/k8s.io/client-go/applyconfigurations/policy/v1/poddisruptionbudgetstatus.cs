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

namespace go.k8s.io.client_go.applyconfigurations.policy;

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using applyconfigurationsmetav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1_package {

partial struct PodDisruptionBudgetStatusApplyConfiguration {
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public map<@string, metav1.Time> DisruptedPods; /*`json:"disruptedPods,omitempty"`*/
    public ж<int32> DisruptionsAllowed; /*`json:"disruptionsAllowed,omitempty"`*/
    public ж<int32> CurrentHealthy; /*`json:"currentHealthy,omitempty"`*/
    public ж<int32> DesiredHealthy; /*`json:"desiredHealthy,omitempty"`*/
    public ж<int32> ExpectedPods; /*`json:"expectedPods,omitempty"`*/
    public slice<applyconfigurationsmetav1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<PodDisruptionBudgetStatusApplyConfiguration> PodDisruptionBudgetStatus() {
    return Ꮡ(new PodDisruptionBudgetStatusApplyConfiguration());
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithDisruptedPods⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, map<@string, metav1.Time> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.DisruptedPods == nil && len(entries) > 0) {
        b.DisruptedPods = new map<@string, metav1.Time>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.DisruptedPods[k] = v;
    }
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithDisruptionsAllowed⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DisruptionsAllowed = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithCurrentHealthy⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentHealthy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithDesiredHealthy⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DesiredHealthy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithExpectedPods⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExpectedPods = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodDisruptionBudgetStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<PodDisruptionBudgetStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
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

} // end v1_package
