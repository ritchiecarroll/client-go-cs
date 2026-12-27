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

namespace go.k8s.io.client_go.applyconfigurations.networking;

using ꓸꓸꓸжIngressPortStatusApplyConfiguration = variadic<ж<v1beta1_package.IngressPortStatusApplyConfiguration>>;

partial class v1beta1_package {

partial struct IngressLoadBalancerIngressApplyConfiguration {
    public ж<@string> IP; /*`json:"ip,omitempty"`*/
    public ж<@string> Hostname; /*`json:"hostname,omitempty"`*/
    public slice<IngressPortStatusApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
}

public static ж<IngressLoadBalancerIngressApplyConfiguration> IngressLoadBalancerIngress() {
    return Ꮡ(new IngressLoadBalancerIngressApplyConfiguration());
}

internal static ж<IngressLoadBalancerIngressApplyConfiguration> WithIP⁔(/*this*/ ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.IP = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressLoadBalancerIngressApplyConfiguration> WithHostname⁔(/*this*/ ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hostname = Ꮡvalue;
    return Ꮡb;
}

internal static ж<IngressLoadBalancerIngressApplyConfiguration> WithPorts⁔(/*this*/ ж<IngressLoadBalancerIngressApplyConfiguration> Ꮡb, params ꓸꓸꓸжIngressPortStatusApplyConfiguration valuesʗp) {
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

} // end v1beta1_package
