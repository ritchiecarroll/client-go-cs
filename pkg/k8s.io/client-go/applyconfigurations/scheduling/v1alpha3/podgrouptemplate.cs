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

partial struct PodGroupTemplateApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<PodGroupSchedulingPolicyApplyConfiguration> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty"`*/
    public ж<PodGroupSchedulingConstraintsApplyConfiguration> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty"`*/
    public slice<PodGroupResourceClaimApplyConfiguration> ResourceClaims; /*`json:"resourceClaims,omitempty"`*/
    public ж<DisruptionModeApplyConfiguration> DisruptionMode; /*`json:"disruptionMode,omitempty"`*/
    public ж<@string> PriorityClassName; /*`json:"priorityClassName,omitempty"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty"`*/
    public ж<schedulingv1alpha3.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty"`*/
}

public static ж<PodGroupTemplateApplyConfiguration> PodGroupTemplate() {
    return Ꮡ(new PodGroupTemplateApplyConfiguration());
}

internal static ж<PodGroupTemplateApplyConfiguration> WithName⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithSchedulingPolicy⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<PodGroupSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingPolicy = value;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithSchedulingConstraints⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<PodGroupSchedulingConstraintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingConstraints = value;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithResourceClaims⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupResourceClaimApplyConfiguration valuesʗp) {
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

internal static ж<PodGroupTemplateApplyConfiguration> WithDisruptionMode⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, ж<DisruptionModeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DisruptionMode = value;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithPriorityClassName⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PriorityClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithPriority⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Priority = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodGroupTemplateApplyConfiguration> WithPreemptionPolicy⁔(/*this*/ ж<PodGroupTemplateApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreemptionPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
