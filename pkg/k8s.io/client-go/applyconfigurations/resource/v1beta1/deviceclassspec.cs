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

using ꓸꓸꓸжDeviceClassConfigurationApplyConfiguration = variadic<ж<v1beta1_package.DeviceClassConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceSelectorApplyConfiguration = variadic<ж<v1beta1_package.DeviceSelectorApplyConfiguration>>;

partial class v1beta1_package {

partial struct DeviceClassSpecApplyConfiguration {
    public slice<DeviceSelectorApplyConfiguration> Selectors; /*`json:"selectors,omitempty"`*/
    public slice<DeviceClassConfigurationApplyConfiguration> Config; /*`json:"config,omitempty"`*/
    public ж<@string> ExtendedResourceName; /*`json:"extendedResourceName,omitempty"`*/
}

public static ж<DeviceClassSpecApplyConfiguration> DeviceClassSpec() {
    return Ꮡ(new DeviceClassSpecApplyConfiguration());
}

internal static ж<DeviceClassSpecApplyConfiguration> WithSelectors⁔(/*this*/ ж<DeviceClassSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSelectorApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithSelectors");
        }
        b.Selectors = append(b.Selectors, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceClassSpecApplyConfiguration> WithConfig⁔(/*this*/ ж<DeviceClassSpecApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceClassConfigurationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConfig");
        }
        b.Config = append(b.Config, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceClassSpecApplyConfiguration> WithExtendedResourceName⁔(/*this*/ ж<DeviceClassSpecApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ExtendedResourceName = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta1_package
