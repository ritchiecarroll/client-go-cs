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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

using schedulingv1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;
using v1beta1 = global::go.k8s.io.api.scheduling.v1beta1_package;

partial class v1beta1_package {

partial struct DisruptionModeApplyConfiguration {
    public ж<schedulingv1beta1.SingleDisruptionMode> Single; /*`json:"single,omitempty"`*/
    public ж<schedulingv1beta1.AllDisruptionMode> All; /*`json:"all,omitempty"`*/
}

public static ж<DisruptionModeApplyConfiguration> DisruptionMode() {
    return Ꮡ(new DisruptionModeApplyConfiguration());
}

internal static ж<DisruptionModeApplyConfiguration> WithSingle⁔(/*this*/ ж<DisruptionModeApplyConfiguration> Ꮡb, schedulingv1beta1.SingleDisruptionMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Single = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DisruptionModeApplyConfiguration> WithAll⁔(/*this*/ ж<DisruptionModeApplyConfiguration> Ꮡb, schedulingv1beta1.AllDisruptionMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.All = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
