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
using ꓸꓸꓸжDeviceDerivedAttributeApplyConfiguration = variadic<ж<v1beta2_package.DeviceDerivedAttributeApplyConfiguration>>;
using ꓸꓸꓸжDeviceSelectorApplyConfiguration = variadic<ж<v1beta2_package.DeviceSelectorApplyConfiguration>>;
using ꓸꓸꓸжDeviceTolerationApplyConfiguration = variadic<ж<v1beta2_package.DeviceTolerationApplyConfiguration>>;

partial class v1beta2_package {

partial struct ExactDeviceRequestApplyConfiguration {
    public ж<@string> DeviceClassName; /*`json:"deviceClassName,omitempty"`*/
    public slice<DeviceSelectorApplyConfiguration> Selectors; /*`json:"selectors,omitempty"`*/
    public ж<resourcev1beta2.DeviceAllocationMode> AllocationMode; /*`json:"allocationMode,omitempty"`*/
    public ж<int64> Count; /*`json:"count,omitempty"`*/
    public ж<bool> AdminAccess; /*`json:"adminAccess,omitempty"`*/
    public slice<DeviceTolerationApplyConfiguration> Tolerations; /*`json:"tolerations,omitempty"`*/
    public ж<CapacityRequirementsApplyConfiguration> Capacity; /*`json:"capacity,omitempty"`*/
    public slice<DeviceDerivedAttributeApplyConfiguration> DerivedAttributes; /*`json:"derivedAttributes,omitempty"`*/
}

public static ж<ExactDeviceRequestApplyConfiguration> ExactDeviceRequest() {
    return Ꮡ(new ExactDeviceRequestApplyConfiguration());
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithDeviceClassName⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.DeviceClassName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithSelectors⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceSelectorApplyConfiguration valuesʗp) {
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

internal static ж<ExactDeviceRequestApplyConfiguration> WithAllocationMode⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, resourcev1beta2.DeviceAllocationMode valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocationMode = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithCount⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Count = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithAdminAccess⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, bool valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AdminAccess = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithTolerations⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceTolerationApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithTolerations");
        }
        b.Tolerations = append(b.Tolerations, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithCapacity⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, ж<CapacityRequirementsApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.Capacity = value;
    return Ꮡb;
}

internal static ж<ExactDeviceRequestApplyConfiguration> WithDerivedAttributes⁔(/*this*/ ж<ExactDeviceRequestApplyConfiguration> Ꮡb, params ꓸꓸꓸжDeviceDerivedAttributeApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithDerivedAttributes");
        }
        b.DerivedAttributes = append(b.DerivedAttributes, values[i].Value);
    }
    return Ꮡb;
}

} // end v1beta2_package
