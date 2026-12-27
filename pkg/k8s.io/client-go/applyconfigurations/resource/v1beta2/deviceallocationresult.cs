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

using ꓸꓸꓸжDeviceAllocationConfigurationApplyConfiguration = variadic<ж<v1beta2_package.DeviceAllocationConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceRequestAllocationResultApplyConfiguration = variadic<ж<v1beta2_package.DeviceRequestAllocationResultApplyConfiguration>>;

partial class v1beta2_package {

partial struct DeviceAllocationResultApplyConfiguration {
    public slice<DeviceRequestAllocationResultApplyConfiguration> Results; /*`json:"results,omitempty"`*/
    public slice<DeviceAllocationConfigurationApplyConfiguration> Config; /*`json:"config,omitempty"`*/
}

public static ж<DeviceAllocationResultApplyConfiguration> DeviceAllocationResult() {
    return Ꮡ(new DeviceAllocationResultApplyConfiguration());
}

internal static ж<DeviceAllocationResultApplyConfiguration> WithResults⁔(/*this*/ ж<DeviceAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceRequestAllocationResultApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithResults");
        }
        b.Results = append(b.Results, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceAllocationResultApplyConfiguration> WithConfig⁔(/*this*/ ж<DeviceAllocationResultApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceAllocationConfigurationApplyConfiguration valuesʗp) {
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

} // end v1beta2_package
