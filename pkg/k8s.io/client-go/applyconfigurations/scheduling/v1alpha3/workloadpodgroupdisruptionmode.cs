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

using schedulingv1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;
using v1alpha3 = global::go.k8s.io.api.scheduling.v1alpha3_package;

partial class v1alpha3_package {

partial struct WorkloadPodGroupDisruptionModeApplyConfiguration {
    public ж<schedulingv1alpha3.WorkloadPodGroupSingleDisruptionMode> Single; /*`json:"single,omitempty"`*/
    public ж<schedulingv1alpha3.WorkloadPodGroupAllDisruptionMode> All; /*`json:"all,omitempty"`*/
}

public static ж<WorkloadPodGroupDisruptionModeApplyConfiguration> WorkloadPodGroupDisruptionMode() {
    return Ꮡ(new WorkloadPodGroupDisruptionModeApplyConfiguration());
}

internal static ж<WorkloadPodGroupDisruptionModeApplyConfiguration> WithSingle⁔(/*this*/ ж<WorkloadPodGroupDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.WorkloadPodGroupSingleDisruptionMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Single = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WorkloadPodGroupDisruptionModeApplyConfiguration> WithAll⁔(/*this*/ ж<WorkloadPodGroupDisruptionModeApplyConfiguration> Ꮡb, schedulingv1alpha3.WorkloadPodGroupAllDisruptionMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.All = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
