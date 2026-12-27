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

using appsv1beta1 = global::go.k8s.io.api.apps.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.apps.v1beta1_package;

partial class v1beta1_package {

partial struct StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration {
    public ж<appsv1beta1.PersistentVolumeClaimRetentionPolicyType> WhenDeleted; /*`json:"whenDeleted,omitempty"`*/
    public ж<appsv1beta1.PersistentVolumeClaimRetentionPolicyType> WhenScaled; /*`json:"whenScaled,omitempty"`*/
}

public static ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> StatefulSetPersistentVolumeClaimRetentionPolicy() {
    return Ꮡ(new StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration());
}

internal static ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> WithWhenDeleted⁔(/*this*/ ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> Ꮡb, appsv1beta1.PersistentVolumeClaimRetentionPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.WhenDeleted = Ꮡvalue;
    return Ꮡb;
}

internal static ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> WithWhenScaled⁔(/*this*/ ж<StatefulSetPersistentVolumeClaimRetentionPolicyApplyConfiguration> Ꮡb, appsv1beta1.PersistentVolumeClaimRetentionPolicyType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.WhenScaled = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
