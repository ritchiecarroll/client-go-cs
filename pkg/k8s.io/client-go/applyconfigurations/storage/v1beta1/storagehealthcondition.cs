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

namespace go.k8s.io.client_go.applyconfigurations.storage;

using v1 = global::go.k8s.io.api.core.v1_package;
using storagev1beta1 = global::go.k8s.io.api.storage.v1beta1_package;
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1beta1 = global::go.k8s.io.api.storage.v1beta1_package;

partial class v1beta1_package {

partial struct StorageHealthConditionApplyConfiguration {
    public ж<storagev1beta1.StorageHealthStatusType> Status; /*`json:"status,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<v1.PersistentVolumeAccessMode> AccessMode; /*`json:"accessMode,omitempty"`*/
    public ж<v1.PersistentVolumeMode> VolumeMode; /*`json:"volumeMode,omitempty"`*/
    public ж<metav1.Time> LastTransitionTime; /*`json:"lastTransitionTime,omitempty"`*/
}

public static ж<StorageHealthConditionApplyConfiguration> StorageHealthCondition() {
    return Ꮡ(new StorageHealthConditionApplyConfiguration());
}

internal static ж<StorageHealthConditionApplyConfiguration> WithStatus⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, storagev1beta1.StorageHealthStatusType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthConditionApplyConfiguration> WithReason⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthConditionApplyConfiguration> WithMessage⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthConditionApplyConfiguration> WithAccessMode⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, v1.PersistentVolumeAccessMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AccessMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthConditionApplyConfiguration> WithVolumeMode⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, v1.PersistentVolumeMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.VolumeMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StorageHealthConditionApplyConfiguration> WithLastTransitionTime⁔(/*this*/ ж<StorageHealthConditionApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastTransitionTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
