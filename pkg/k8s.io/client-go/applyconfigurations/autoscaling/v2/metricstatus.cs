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
using v2 = global::go.k8s.io.api.autoscaling.v2_package;

partial class v2_package {

partial struct MetricStatusApplyConfiguration {
    public ж<autoscalingv2.MetricSourceType> Type; /*`json:"type,omitempty"`*/
    public ж<ObjectMetricStatusApplyConfiguration> Object; /*`json:"object,omitempty"`*/
    public ж<PodsMetricStatusApplyConfiguration> Pods; /*`json:"pods,omitempty"`*/
    public ж<ResourceMetricStatusApplyConfiguration> Resource; /*`json:"resource,omitempty"`*/
    public ж<ContainerResourceMetricStatusApplyConfiguration> ContainerResource; /*`json:"containerResource,omitempty"`*/
    public ж<ExternalMetricStatusApplyConfiguration> External; /*`json:"external,omitempty"`*/
}

public static ж<MetricStatusApplyConfiguration> MetricStatus() {
    return Ꮡ(new MetricStatusApplyConfiguration());
}

internal static ж<MetricStatusApplyConfiguration> WithType⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, autoscalingv2.MetricSourceType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MetricStatusApplyConfiguration> WithObject⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, ж<ObjectMetricStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Object = value;
    return Ꮡb;
}

internal static ж<MetricStatusApplyConfiguration> WithPods⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, ж<PodsMetricStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Pods = value;
    return Ꮡb;
}

internal static ж<MetricStatusApplyConfiguration> WithResource⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, ж<ResourceMetricStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resource = value;
    return Ꮡb;
}

internal static ж<MetricStatusApplyConfiguration> WithContainerResource⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, ж<ContainerResourceMetricStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ContainerResource = value;
    return Ꮡb;
}

internal static ж<MetricStatusApplyConfiguration> WithExternal⁔(/*this*/ ж<MetricStatusApplyConfiguration> Ꮡb, ж<ExternalMetricStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.External = value;
    return Ꮡb;
}

} // end v2_package
