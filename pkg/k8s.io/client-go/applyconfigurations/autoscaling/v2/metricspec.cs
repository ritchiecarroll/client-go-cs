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

partial struct MetricSpecApplyConfiguration {
    public ж<autoscalingv2.MetricSourceType> Type; /*`json:"type,omitempty"`*/
    public ж<ObjectMetricSourceApplyConfiguration> Object; /*`json:"object,omitempty"`*/
    public ж<PodsMetricSourceApplyConfiguration> Pods; /*`json:"pods,omitempty"`*/
    public ж<ResourceMetricSourceApplyConfiguration> Resource; /*`json:"resource,omitempty"`*/
    public ж<ContainerResourceMetricSourceApplyConfiguration> ContainerResource; /*`json:"containerResource,omitempty"`*/
    public ж<ExternalMetricSourceApplyConfiguration> External; /*`json:"external,omitempty"`*/
}

public static ж<MetricSpecApplyConfiguration> MetricSpec() {
    return Ꮡ(new MetricSpecApplyConfiguration());
}

internal static ж<MetricSpecApplyConfiguration> WithType⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, autoscalingv2.MetricSourceType valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Type = Ꮡvalue;
    return Ꮡb;
}

internal static ж<MetricSpecApplyConfiguration> WithObject⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, ж<ObjectMetricSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Object = value;
    return Ꮡb;
}

internal static ж<MetricSpecApplyConfiguration> WithPods⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, ж<PodsMetricSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Pods = value;
    return Ꮡb;
}

internal static ж<MetricSpecApplyConfiguration> WithResource⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, ж<ResourceMetricSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Resource = value;
    return Ꮡb;
}

internal static ж<MetricSpecApplyConfiguration> WithContainerResource⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, ж<ContainerResourceMetricSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ContainerResource = value;
    return Ꮡb;
}

internal static ж<MetricSpecApplyConfiguration> WithExternal⁔(/*this*/ ж<MetricSpecApplyConfiguration> Ꮡb, ж<ExternalMetricSourceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.External = value;
    return Ꮡb;
}

} // end v2_package
