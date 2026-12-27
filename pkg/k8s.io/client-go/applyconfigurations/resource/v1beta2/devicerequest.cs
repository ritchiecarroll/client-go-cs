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

using ꓸꓸꓸжDeviceSubRequestApplyConfiguration = variadic<ж<v1beta2_package.DeviceSubRequestApplyConfiguration>>;

partial class v1beta2_package {

partial struct DeviceRequestApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<ExactDeviceRequestApplyConfiguration> Exactly; /*`json:"exactly,omitempty"`*/
    public slice<DeviceSubRequestApplyConfiguration> FirstAvailable; /*`json:"firstAvailable,omitempty"`*/
}

public static ж<DeviceRequestApplyConfiguration> DeviceRequest() {
    return Ꮡ(new DeviceRequestApplyConfiguration());
}

internal static ж<DeviceRequestApplyConfiguration> WithName⁔(/*this*/ ж<DeviceRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceRequestApplyConfiguration> WithExactly⁔(/*this*/ ж<DeviceRequestApplyConfiguration> Ꮡb, ж<ExactDeviceRequestApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Exactly = value;
    return Ꮡb;
}

internal static ж<DeviceRequestApplyConfiguration> WithFirstAvailable⁔(/*this*/ ж<DeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSubRequestApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithFirstAvailable");
        }
        b.FirstAvailable = append(b.FirstAvailable, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta2_package
