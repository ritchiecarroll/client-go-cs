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
using ꓸꓸꓸv1ꓸPersistentVolumeAccessMode = variadic<global::go.k8s.io.api.core.v1_package.PersistentVolumeAccessMode>;
using ꓸꓸꓸжPersistentVolumeClaimConditionApplyConfiguration = variadic<ж<v1_package.PersistentVolumeClaimConditionApplyConfiguration>>;

partial class v1_package {

partial struct PersistentVolumeClaimStatusApplyConfiguration {
    public ж<corev1.PersistentVolumeClaimPhase> Phase; /*`json:"phase,omitempty"`*/
    public slice<corev1.PersistentVolumeAccessMode> AccessModes; /*`json:"accessModes,omitempty"`*/
    public ж<corev1.ResourceList> Capacity; /*`json:"capacity,omitempty"`*/
    public slice<PersistentVolumeClaimConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
    public ж<corev1.ResourceList> AllocatedResources; /*`json:"allocatedResources,omitempty"`*/
    public map<corev1.ResourceName, corev1.ClaimResourceStatus> AllocatedResourceStatuses; /*`json:"allocatedResourceStatuses,omitempty"`*/
    public ж<@string> CurrentVolumeAttributesClassName; /*`json:"currentVolumeAttributesClassName,omitempty"`*/
    public ж<ModifyVolumeStatusApplyConfiguration> ModifyVolumeStatus; /*`json:"modifyVolumeStatus,omitempty"`*/
    public ж<VolumeHealthStatusApplyConfiguration> HealthStatus; /*`json:"healthStatus,omitempty"`*/
}

public static ж<PersistentVolumeClaimStatusApplyConfiguration> PersistentVolumeClaimStatus() {
    return Ꮡ(new PersistentVolumeClaimStatusApplyConfiguration());
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithPhase⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumeClaimPhase valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Phase = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAccessModes⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸv1ꓸPersistentVolumeAccessMode valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.AccessModes = append(b.AccessModes, values[i]);
    }
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithCapacity⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Capacity = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPersistentVolumeClaimConditionApplyConfiguration valuesʗp) {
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

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAllocatedResources⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocatedResources = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithAllocatedResourceStatuses⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, map<corev1.ResourceName, corev1.ClaimResourceStatus> entries) {
    ref var b = ref Ꮡb.DerefOrNull();

    if (b.AllocatedResourceStatuses == nil && len(entries) > 0) {
        b.AllocatedResourceStatuses = new map<corev1.ResourceName, corev1.ClaimResourceStatus>(len(entries));
    }
    foreach (var (k, v) in entries) {
        b.AllocatedResourceStatuses[k] = v;
    }
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithCurrentVolumeAttributesClassName⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.CurrentVolumeAttributesClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithModifyVolumeStatus⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, ж<ModifyVolumeStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ModifyVolumeStatus = value;
    return Ꮡb;
}

internal static ж<PersistentVolumeClaimStatusApplyConfiguration> WithHealthStatus⁔(/*this*/ ж<PersistentVolumeClaimStatusApplyConfiguration> Ꮡb, ж<VolumeHealthStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.HealthStatus = value;
    return Ꮡb;
}

} // end v1_package
