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

namespace go.k8s.io.client_go.applyconfigurations.resource;

using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta1_package {

partial struct NetworkDeviceDataApplyConfiguration {
    public ж<@string> InterfaceName; /*`json:"interfaceName,omitempty"`*/
    public slice<@string> IPs; /*`json:"ips,omitempty"`*/
    public ж<@string> HardwareAddress; /*`json:"hardwareAddress,omitempty"`*/
}

public static ж<NetworkDeviceDataApplyConfiguration> NetworkDeviceData() {
    return Ꮡ(new NetworkDeviceDataApplyConfiguration());
}

internal static ж<NetworkDeviceDataApplyConfiguration> WithInterfaceName⁔(/*this*/ ж<NetworkDeviceDataApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.InterfaceName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<NetworkDeviceDataApplyConfiguration> WithIPs⁔(/*this*/ ж<NetworkDeviceDataApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.IPs = append(b.IPs, values[i]);
    }
    return Ꮡb;
}

internal static ж<NetworkDeviceDataApplyConfiguration> WithHardwareAddress⁔(/*this*/ ж<NetworkDeviceDataApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.HardwareAddress = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
