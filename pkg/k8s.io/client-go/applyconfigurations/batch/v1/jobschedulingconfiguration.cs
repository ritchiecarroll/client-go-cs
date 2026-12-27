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

namespace go.k8s.io.client_go.applyconfigurations.batch;

using v1alpha3 = global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package;
using ꓸꓸꓸжv1alpha3ꓸWorkloadPodGroupResourceClaimApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.scheduling.v1alpha3_package.WorkloadPodGroupResourceClaimApplyConfiguration>>;

partial class v1_package {

partial struct JobSchedulingConfigurationApplyConfiguration {
    public ж<v1alpha3.WorkloadPodGroupSchedulingPolicyApplyConfiguration> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty"`*/
    public ж<v1alpha3.WorkloadPodGroupSchedulingConstraintsApplyConfiguration> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty"`*/
    public ж<v1alpha3.WorkloadPodGroupDisruptionModeApplyConfiguration> DisruptionMode; /*`json:"disruptionMode,omitempty"`*/
    public slice<v1alpha3.WorkloadPodGroupResourceClaimApplyConfiguration> ResourceClaims; /*`json:"resourceClaims,omitempty"`*/
}

public static ж<JobSchedulingConfigurationApplyConfiguration> JobSchedulingConfiguration() {
    return Ꮡ(new JobSchedulingConfigurationApplyConfiguration());
}

internal static ж<JobSchedulingConfigurationApplyConfiguration> WithSchedulingPolicy⁔(/*this*/ ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingPolicy = value;
    return Ꮡb;
}

internal static ж<JobSchedulingConfigurationApplyConfiguration> WithSchedulingConstraints⁔(/*this*/ ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupSchedulingConstraintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingConstraints = value;
    return Ꮡb;
}

internal static ж<JobSchedulingConfigurationApplyConfiguration> WithDisruptionMode⁔(/*this*/ ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, ж<v1alpha3.WorkloadPodGroupDisruptionModeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DisruptionMode = value;
    return Ꮡb;
}

internal static ж<JobSchedulingConfigurationApplyConfiguration> WithResourceClaims⁔(/*this*/ ж<JobSchedulingConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1alpha3ꓸWorkloadPodGroupResourceClaimApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResourceClaims");
        }
        b.ResourceClaims = append(b.ResourceClaims, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
