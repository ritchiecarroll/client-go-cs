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

partial struct CompositePodGroupSpecApplyConfiguration {
    public ж<@string> ParentCompositePodGroupName; /*`json:"parentCompositePodGroupName,omitempty"`*/
    public ж<WorkloadReferenceApplyConfiguration> WorkloadRef; /*`json:"workloadRef,omitempty"`*/
    public ж<CompositePodGroupSchedulingPolicyApplyConfiguration> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty"`*/
    public ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty"`*/
    public ж<CompositeDisruptionModeApplyConfiguration> DisruptionMode; /*`json:"disruptionMode,omitempty"`*/
    public ж<@string> PriorityClassName; /*`json:"priorityClassName,omitempty"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty"`*/
    public ж<schedulingv1alpha3.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty"`*/
}

public static ж<CompositePodGroupSpecApplyConfiguration> CompositePodGroupSpec() {
    return Ꮡ(new CompositePodGroupSpecApplyConfiguration());
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithParentCompositePodGroupName⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ParentCompositePodGroupName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithWorkloadRef⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<WorkloadReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.WorkloadRef = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithSchedulingPolicy⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingPolicy = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithSchedulingConstraints⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingConstraints = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithDisruptionMode⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, ж<CompositeDisruptionModeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DisruptionMode = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithPriorityClassName⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PriorityClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithPriority⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Priority = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupSpecApplyConfiguration> WithPreemptionPolicy⁔(/*this*/ ж<CompositePodGroupSpecApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreemptionPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
