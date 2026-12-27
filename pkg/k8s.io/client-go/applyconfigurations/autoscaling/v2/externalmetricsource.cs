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

partial struct ExternalMetricSourceApplyConfiguration {
    public ж<MetricIdentifierApplyConfiguration> Metric; /*`json:"metric,omitempty"`*/
    public ж<MetricTargetApplyConfiguration> Target; /*`json:"target,omitempty"`*/
}

public static ж<ExternalMetricSourceApplyConfiguration> ExternalMetricSource() {
    return Ꮡ(new ExternalMetricSourceApplyConfiguration());
}

internal static ж<ExternalMetricSourceApplyConfiguration> WithMetric⁔(/*this*/ ж<ExternalMetricSourceApplyConfiguration> Ꮡb, ж<MetricIdentifierApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Metric = value;
    return Ꮡb;
}

internal static ж<ExternalMetricSourceApplyConfiguration> WithTarget⁔(/*this*/ ж<ExternalMetricSourceApplyConfiguration> Ꮡb, ж<MetricTargetApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Target = value;
    return Ꮡb;
}

} // end v2_package
