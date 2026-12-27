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

using ꓸꓸꓸжEndpointAddressApplyConfiguration = variadic<ж<v1_package.EndpointAddressApplyConfiguration>>;
using ꓸꓸꓸжEndpointPortApplyConfiguration = variadic<ж<v1_package.EndpointPortApplyConfiguration>>;

partial class v1_package {

partial struct EndpointSubsetApplyConfiguration {
    public slice<EndpointAddressApplyConfiguration> Addresses; /*`json:"addresses,omitempty"`*/
    public slice<EndpointAddressApplyConfiguration> NotReadyAddresses; /*`json:"notReadyAddresses,omitempty"`*/
    public slice<EndpointPortApplyConfiguration> Ports; /*`json:"ports,omitempty"`*/
}

public static ж<EndpointSubsetApplyConfiguration> EndpointSubset() {
    return Ꮡ(new EndpointSubsetApplyConfiguration());
}

internal static ж<EndpointSubsetApplyConfiguration> WithAddresses⁔(/*this*/ ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointAddressApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithAddresses");
        }
        b.Addresses = append(b.Addresses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EndpointSubsetApplyConfiguration> WithNotReadyAddresses⁔(/*this*/ ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointAddressApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithNotReadyAddresses");
        }
        b.NotReadyAddresses = append(b.NotReadyAddresses, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<EndpointSubsetApplyConfiguration> WithPorts⁔(/*this*/ ж<EndpointSubsetApplyConfiguration> Ꮡb, params ꓸꓸꓸжEndpointPortApplyConfiguration valuesʗp) {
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
