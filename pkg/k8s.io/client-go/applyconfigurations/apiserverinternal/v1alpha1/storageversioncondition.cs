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

namespace go.k8s.io.client_go.applyconfigurations.apiserverinternal;

using apiserverinternalv1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1alpha1 = global::go.k8s.io.api.apiserverinternal.v1alpha1_package;

partial class v1alpha1_package {

partial struct StorageVersionConditionApplyConfiguration {
    public ж<apiserverinternalv1alpha1.StorageVersionConditionType> Type; /*`json:"type,omitempty"`*/
    public ж<apiserverinternalv1alpha1.ConditionStatus> Status; /*`json:"status,omitempty"`*/
    public ж<int64> ObservedGeneration; /*`json:"observedGeneration,omitempty"`*/
    public ж<v1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
}

public static ж<StorageVersionConditionApplyConfiguration> StorageVersionCondition() {
    return Ꮡ(new StorageVersionConditionApplyConfiguration());
}

internal static ж<StorageVersionConditionApplyConfiguration> WithType⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, apiserverinternalv1alpha1.StorageVersionConditionType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, apiserverinternalv1alpha1.ConditionStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionConditionApplyConfiguration> WithObservedGeneration⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ObservedGeneration = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, v1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionConditionApplyConfiguration> WithReason⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageVersionConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<StorageVersionConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha1_package
