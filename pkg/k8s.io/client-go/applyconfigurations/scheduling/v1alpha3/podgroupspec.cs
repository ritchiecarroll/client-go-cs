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
using ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupResourceClaimApplyConfiguration>>;

partial class v1alpha3_package {

partial struct PodGroupSpecApplyConfiguration {
    public ж<@string> ParentCompositePodGroupName; /*`json:"parentCompositePodGroupName,omitempty"`*/
    public ж<WorkloadReferenceApplyConfiguration> WorkloadRef; /*`json:"workloadRef,omitempty"`*/
    public ж<PodGroupSchedulingPolicyApplyConfiguration> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty"`*/
    public ж<PodGroupSchedulingConstraintsApplyConfiguration> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty"`*/
    public slice<PodGroupResourceClaimApplyConfiguration> ResourceClaims; /*`json:"resourceClaims,omitempty"`*/
    public ж<DisruptionModeApplyConfiguration> DisruptionMode; /*`json:"disruptionMode,omitempty"`*/
    public ж<@string> PriorityClassName; /*`json:"priorityClassName,omitempty"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty"`*/
    public ж<schedulingv1alpha3.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty"`*/
}

public static ж<PodGroupSpecApplyConfiguration> PodGroupSpec() {
    return Ꮡ(new PodGroupSpecApplyConfiguration());
}

internal static ж<PodGroupSpecApplyConfiguration> WithParentCompositePodGroupName⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ParentCompositePodGroupName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithWorkloadRef⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<WorkloadReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WorkloadRef = value;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithSchedulingPolicy⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<PodGroupSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingPolicy = value;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithSchedulingConstraints⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<PodGroupSchedulingConstraintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingConstraints = value;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithResourceClaims⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration valuesʗp) {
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

internal static ж<PodGroupSpecApplyConfiguration> WithDisruptionMode⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, ж<DisruptionModeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DisruptionMode = value;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithPriorityClassName⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PriorityClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithPriority⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Priority = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupSpecApplyConfiguration> WithPreemptionPolicy⁔(/*this*/ ж<PodGroupSpecApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreemptionPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
