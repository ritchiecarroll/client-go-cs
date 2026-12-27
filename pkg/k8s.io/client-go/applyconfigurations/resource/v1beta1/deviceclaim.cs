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

using ꓸꓸꓸжDeviceClaimConfigurationApplyConfiguration = variadic<ж<v1beta1_package.DeviceClaimConfigurationApplyConfiguration>>;
using ꓸꓸꓸжDeviceConstraintApplyConfiguration = variadic<ж<v1beta1_package.DeviceConstraintApplyConfiguration>>;
using ꓸꓸꓸжDeviceRequestApplyConfiguration = variadic<ж<v1beta1_package.DeviceRequestApplyConfiguration>>;

partial class v1beta1_package {

partial struct DeviceClaimApplyConfiguration {
    public slice<DeviceRequestApplyConfiguration> Requests; /*`json:"requests,omitempty"`*/
    public slice<DeviceConstraintApplyConfiguration> Constraints; /*`json:"constraints,omitempty"`*/
    public slice<DeviceClaimConfigurationApplyConfiguration> Config; /*`json:"config,omitempty"`*/
}

public static ж<DeviceClaimApplyConfiguration> DeviceClaim() {
    return Ꮡ(new DeviceClaimApplyConfiguration());
}

internal static ж<DeviceClaimApplyConfiguration> WithRequests⁔(/*this*/ ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceRequestApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithRequests");
        }
        b.Requests = append(b.Requests, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceClaimApplyConfiguration> WithConstraints⁔(/*this*/ ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceConstraintApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithConstraints");
        }
        b.Constraints = append(b.Constraints, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<DeviceClaimApplyConfiguration> WithConfig⁔(/*this*/ ж<DeviceClaimApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceClaimConfigurationApplyConfiguration valuesʗp) {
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

} // end v1beta1_package
