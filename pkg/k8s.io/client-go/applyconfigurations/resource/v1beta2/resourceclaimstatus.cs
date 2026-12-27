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

using ꓸꓸꓸжAllocatedDeviceStatusApplyConfiguration = variadic<ж<v1beta2_package.AllocatedDeviceStatusApplyConfiguration>>;
using ꓸꓸꓸжResourceClaimConsumerReferenceApplyConfiguration = variadic<ж<v1beta2_package.ResourceClaimConsumerReferenceApplyConfiguration>>;

partial class v1beta2_package {

partial struct ResourceClaimStatusApplyConfiguration {
    public ж<AllocationResultApplyConfiguration> Allocation; /*`json:"allocation,omitempty"`*/
    public slice<ResourceClaimConsumerReferenceApplyConfiguration> ReservedFor; /*`json:"reservedFor,omitempty"`*/
    public slice<AllocatedDeviceStatusApplyConfiguration> Devices; /*`json:"devices,omitempty"`*/
}

public static ж<ResourceClaimStatusApplyConfiguration> ResourceClaimStatus() {
    return Ꮡ(new ResourceClaimStatusApplyConfiguration());
}

internal static ж<ResourceClaimStatusApplyConfiguration> WithAllocation⁔(/*this*/ ж<ResourceClaimStatusApplyConfiguration> Ꮡb, ж<AllocationResultApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Allocation = value;
    return Ꮡb;
}

internal static ж<ResourceClaimStatusApplyConfiguration> WithReservedFor⁔(/*this*/ ж<ResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжResourceClaimConsumerReferenceApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithReservedFor");
        }
        b.ReservedFor = append(b.ReservedFor, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ResourceClaimStatusApplyConfiguration> WithDevices⁔(/*this*/ ж<ResourceClaimStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжAllocatedDeviceStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithDevices");
        }
        b.Devices = append(b.Devices, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta2_package
