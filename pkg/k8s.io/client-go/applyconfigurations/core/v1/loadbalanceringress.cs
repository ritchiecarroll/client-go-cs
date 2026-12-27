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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;
using ꓸꓸꓸжPortStatusApplyConfiguration = variadic<ж<v1_package.PortStatusApplyConfiguration>>;

partial class v1_package {

partial struct LoadBalancerIngressApplyConfiguration {
    public ж<@string> IP; /*`json:"ip,omitempty"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty"`*/
    public ж<corev1.LoadBalancerIPMode> IPMode; /*`json:"ipMode,omitempty"`*/
    public slice<PortStatusApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
}

public static ж<LoadBalancerIngressApplyConfiguration> LoadBalancerIngress() {
    return Ꮡ(new LoadBalancerIngressApplyConfiguration());
}

internal static ж<LoadBalancerIngressApplyConfiguration> WithIP⁔(/*this*/ ж<LoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LoadBalancerIngressApplyConfiguration> WithHostname⁔(/*this*/ ж<LoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hostname = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LoadBalancerIngressApplyConfiguration> WithIPMode⁔(/*this*/ ж<LoadBalancerIngressApplyConfiguration> Ꮡb, corev1.LoadBalancerIPMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IPMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LoadBalancerIngressApplyConfiguration> WithPorts⁔(/*this*/ ж<LoadBalancerIngressApplyConfiguration> Ꮡb, params ꓸꓸꓸжPortStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPorts");
        }
        b.Ports = append(b.Ports, values[i].Value);
    }
    return Ꮡb;
}

} // end v1_package
