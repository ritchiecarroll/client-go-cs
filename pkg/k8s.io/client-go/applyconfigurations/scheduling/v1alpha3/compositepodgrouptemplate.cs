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
using ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.CompositePodGroupTemplateApplyConfiguration>>;
using ꓸꓸꓸжPodGroupTemplateApplyConfiguration = variadic<ж<v1alpha3_package.PodGroupTemplateApplyConfiguration>>;

partial class v1alpha3_package {

partial struct CompositePodGroupTemplateApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<CompositePodGroupSchedulingPolicyApplyConfiguration> SchedulingPolicy; /*`json:"schedulingPolicy,omitempty"`*/
    public ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> SchedulingConstraints; /*`json:"schedulingConstraints,omitempty"`*/
    public ж<CompositeDisruptionModeApplyConfiguration> DisruptionMode; /*`json:"disruptionMode,omitempty"`*/
    public ж<@string> PriorityClassName; /*`json:"priorityClassName,omitempty"`*/
    public ж<int32> Priority; /*`json:"priority,omitempty"`*/
    public ж<schedulingv1alpha3.PreemptionPolicy> PreemptionPolicy; /*`json:"preemptionPolicy,omitempty"`*/
    public slice<PodGroupTemplateApplyConfiguration> PodGroupTemplates; /*`json:"podGroupTemplates,omitempty"`*/
    public slice<CompositePodGroupTemplateApplyConfiguration> CompositePodGroupTemplates; /*`json:"compositePodGroupTemplates,omitempty"`*/
}

public static ж<CompositePodGroupTemplateApplyConfiguration> CompositePodGroupTemplate() {
    return Ꮡ(new CompositePodGroupTemplateApplyConfiguration());
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithName⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithSchedulingPolicy⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingPolicyApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingPolicy = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithSchedulingConstraints⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositePodGroupSchedulingConstraintsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.SchedulingConstraints = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithDisruptionMode⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, ж<CompositeDisruptionModeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DisruptionMode = value;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithPriorityClassName⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PriorityClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithPriority⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Priority = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithPreemptionPolicy⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, schedulingv1alpha3.PreemptionPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PreemptionPolicy = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithPodGroupTemplates⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжPodGroupTemplateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPodGroupTemplates");
        }
        b.PodGroupTemplates = append(b.PodGroupTemplates, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<CompositePodGroupTemplateApplyConfiguration> WithCompositePodGroupTemplates⁔(/*this*/ ж<CompositePodGroupTemplateApplyConfiguration> Ꮡb, params ꓸꓸꓸжCompositePodGroupTemplateApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithCompositePodGroupTemplates");
        }
        b.CompositePodGroupTemplates = append(b.CompositePodGroupTemplates, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha3_package
