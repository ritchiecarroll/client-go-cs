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

using resourcev1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using v1beta2 = global::go.k8s.io.api.resource.v1beta2_package;
using ꓸꓸꓸstring = variadic<@string>;

partial class v1beta2_package {

partial struct DeviceAllocationConfigurationApplyConfiguration {
    public ж<resourcev1beta2.AllocationConfigSource> Source; /*`json:"source,omitempty"`*/
    public slice<@string> Requests; /*`json:"requests,omitempty"`*/
    /*embed*/ public DeviceConfigurationApplyConfiguration DeviceConfigurationApplyConfiguration; /*`json:""`*/
}

public static ж<DeviceAllocationConfigurationApplyConfiguration> DeviceAllocationConfiguration() {
    return Ꮡ(new DeviceAllocationConfigurationApplyConfiguration());
}

internal static ж<DeviceAllocationConfigurationApplyConfiguration> WithSource⁔(/*this*/ ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, resourcev1beta2.AllocationConfigSource valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Source = Ꮡvalue;
    return Ꮡb;
}

internal static ж<DeviceAllocationConfigurationApplyConfiguration> WithRequests⁔(/*this*/ ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Requests = append(b.Requests, values[i]);
    }
    return Ꮡb;
}

internal static ж<DeviceAllocationConfigurationApplyConfiguration> WithOpaque⁔(/*this*/ ж<DeviceAllocationConfigurationApplyConfiguration> Ꮡb, ж<OpaqueDeviceConfigurationApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.DeviceConfigurationApplyConfiguration.Opaque = value;
    return Ꮡb;
}

} // end v1beta2_package
