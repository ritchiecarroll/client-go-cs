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

partial class v1_package {

partial struct ModifyVolumeStatusApplyConfiguration {
    public ж<@string> TargetVolumeAttributesClassName; /*`json:"targetVolumeAttributesClassName,omitempty"`*/
    public ж<corev1.PersistentVolumeClaimModifyVolumeStatus> Status; /*`json:"status,omitempty"`*/
}

public static ж<ModifyVolumeStatusApplyConfiguration> ModifyVolumeStatus() {
    return Ꮡ(new ModifyVolumeStatusApplyConfiguration());
}

internal static ж<ModifyVolumeStatusApplyConfiguration> WithTargetVolumeAttributesClassName⁔(/*this*/ ж<ModifyVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TargetVolumeAttributesClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ModifyVolumeStatusApplyConfiguration> WithStatus⁔(/*this*/ ж<ModifyVolumeStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumeClaimModifyVolumeStatus valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Status = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
