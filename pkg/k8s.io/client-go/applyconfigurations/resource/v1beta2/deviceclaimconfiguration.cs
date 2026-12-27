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

partial class v1beta2_package {

partial struct DeviceClaimConfigurationApplyConfiguration {
    public slice<@string> Requests; /*`json:"requests,omitempty"`*/
    /*embed*/ public DeviceConfigurationApplyConfiguration DeviceConfigurationApplyConfiguration; /*`json:""`*/
}

public static ж<DeviceClaimConfigurationApplyConfiguration> DeviceClaimConfiguration() {
    return Ꮡ(new DeviceClaimConfigurationApplyConfiguration());
}

internal static ж<DeviceClaimConfigurationApplyConfiguration> WithRequests⁔(/*this*/ ж<DeviceClaimConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Requests = append(b.Requests, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceClaimConfigurationApplyConfiguration> WithOpaque⁔(/*this*/ ж<DeviceClaimConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DeviceConfigurationApplyConfiguration.Opaque = value;
    return Ꮡb;
}

} // end v1beta2_package
