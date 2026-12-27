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

namespace go.k8s.io.client_go.applyconfigurations.autoscaling;

using autoscalingv2 = global::go.k8s.io.api.autoscaling.v2_package;
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v2 = global::go.k8s.io.api.autoscaling.v2_package;

partial class v2_package {

partial struct MetricTargetApplyConfiguration {
    public ж<autoscalingv2.MetricTargetType> Type; /*`json:"type,omitempty"`*/
    public ж<resource.Quantity> Value; /*`json:"value,omitempty"`*/
    public ж<resource.Quantity> AverageValue; /*`json:"averageValue,omitempty"`*/
    public ж<int32> AverageUtilization; /*`json:"averageUtilization,omitempty"`*/
}

public static ж<MetricTargetApplyConfiguration> MetricTarget() {
    return Ꮡ(new MetricTargetApplyConfiguration());
}

internal static ж<MetricTargetApplyConfiguration> WithType⁔(/*this*/ ж<MetricTargetApplyConfiguration> Ꮡb, autoscalingv2.MetricTargetType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MetricTargetApplyConfiguration> WithValue⁔(/*this*/ ж<MetricTargetApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Value = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MetricTargetApplyConfiguration> WithAverageValue⁔(/*this*/ ж<MetricTargetApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AverageValue = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MetricTargetApplyConfiguration> WithAverageUtilization⁔(/*this*/ ж<MetricTargetApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AverageUtilization = Ꮡvalue;
    return Ꮡb;
}

} // end v2_package
