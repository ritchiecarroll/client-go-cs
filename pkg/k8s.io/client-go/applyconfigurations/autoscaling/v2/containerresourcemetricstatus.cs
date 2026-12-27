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

using v1 = global::go.k8s.io.api.core.v1_package;

partial class v2_package {

partial struct ContainerResourceMetricStatusApplyConfiguration {
    public ж<v1.ResourceName> Name; /*`json:"name,omitempty"`*/
    public ж<MetricValueStatusApplyConfiguration> Current; /*`json:"current,omitempty"`*/
    public ж<@string> Container; /*`json:"container,omitempty"`*/
}

public static ж<ContainerResourceMetricStatusApplyConfiguration> ContainerResourceMetricStatus() {
    return Ꮡ(new ContainerResourceMetricStatusApplyConfiguration());
}

internal static ж<ContainerResourceMetricStatusApplyConfiguration> WithName⁔(/*this*/ ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, v1.ResourceName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerResourceMetricStatusApplyConfiguration> WithCurrent⁔(/*this*/ ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, ж<MetricValueStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Current = value;
    return Ꮡb;
}

internal static ж<ContainerResourceMetricStatusApplyConfiguration> WithContainer⁔(/*this*/ ж<ContainerResourceMetricStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Container = Ꮡvalue;
    return Ꮡb;
}

} // end v2_package
