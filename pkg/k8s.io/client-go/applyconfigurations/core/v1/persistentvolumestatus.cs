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
using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct PersistentVolumeStatusApplyConfiguration {
    public ж<corev1.PersistentVolumePhase> Phase; /*`json:"phase,omitempty"`*/
    public ж<@string> Message; /*`json:"message,omitempty"`*/
    public ж<@string> Reason; /*`json:"reason,omitempty"`*/
    public ж<metav1.Time> LastPhaseTransitionTime; /*`json:"lastPhaseTransitionTime,omitempty"`*/
}

public static ж<PersistentVolumeStatusApplyConfiguration> PersistentVolumeStatus() {
    return Ꮡ(new PersistentVolumeStatusApplyConfiguration());
}

internal static ж<PersistentVolumeStatusApplyConfiguration> WithPhase⁔(/*this*/ ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, corev1.PersistentVolumePhase valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Phase = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeStatusApplyConfiguration> WithMessage⁔(/*this*/ ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Message = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeStatusApplyConfiguration> WithReason⁔(/*this*/ ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Reason = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PersistentVolumeStatusApplyConfiguration> WithLastPhaseTransitionTime⁔(/*this*/ ж<PersistentVolumeStatusApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.LastPhaseTransitionTime = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
