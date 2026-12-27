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

partial class v2_package {

partial struct ObjectMetricSourceApplyConfiguration {
    public ж<CrossVersionObjectReferenceApplyConfiguration> DescribedObject; /*`json:"describedObject,omitempty"`*/
    public ж<MetricTargetApplyConfiguration> Target; /*`json:"target,omitempty"`*/
    public ж<MetricIdentifierApplyConfiguration> Metric; /*`json:"metric,omitempty"`*/
}

public static ж<ObjectMetricSourceApplyConfiguration> ObjectMetricSource() {
    return Ꮡ(new ObjectMetricSourceApplyConfiguration());
}

internal static ж<ObjectMetricSourceApplyConfiguration> WithDescribedObject⁔(/*this*/ ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<CrossVersionObjectReferenceApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DescribedObject = value;
    return Ꮡb;
}

internal static ж<ObjectMetricSourceApplyConfiguration> WithTarget⁔(/*this*/ ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Target = value;
    return Ꮡb;
}

internal static ж<ObjectMetricSourceApplyConfiguration> WithMetric⁔(/*this*/ ж<ObjectMetricSourceApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Metric = value;
    return Ꮡb;
}

} // end v2_package
