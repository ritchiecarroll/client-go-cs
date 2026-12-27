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

namespace go.k8s.io.client_go.applyconfigurations.core;

using metav1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using v1 = global::go.k8s.io.client_go.applyconfigurations.meta.v1_package;
using ꓸꓸꓸжv1ꓸConditionApplyConfiguration = variadic<ж<global::go.k8s.io.client_go.applyconfigurations.meta.v1_package.ConditionApplyConfiguration>>;

partial class v1_package {

partial struct ServiceStatusApplyConfiguration {
    public ж<LoadBalancerStatusApplyConfiguration> LoadBalancer; /*`json:"loadBalancer,omitempty"`*/
    public slice<metav1.ConditionApplyConfiguration> Conditions; /*`json:"conditions,omitempty"`*/
}

public static ж<ServiceStatusApplyConfiguration> ServiceStatus() {
    return Ꮡ(new ServiceStatusApplyConfiguration());
}

internal static ж<ServiceStatusApplyConfiguration> WithLoadBalancer⁔(/*this*/ ж<ServiceStatusApplyConfiguration> Ꮡb, ж<LoadBalancerStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.LoadBalancer = value;
    return Ꮡb;
}

internal static ж<ServiceStatusApplyConfiguration> WithConditions⁔(/*this*/ ж<ServiceStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжv1ꓸConditionApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConditions");
        }
        b.Conditions = append(b.Conditions, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
