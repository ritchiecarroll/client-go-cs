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

using ꓸꓸꓸжPartitionTypeStatusApplyConfiguration = variadic<ж<v1alpha3_package.PartitionTypeStatusApplyConfiguration>>;

partial class v1alpha3_package {

partial struct PoolStatusApplyConfiguration {
    public ж<@string> Driver; /*`json:"driver,omitempty"`*/
    public ж<@string> PoolName; /*`json:"poolName,omitempty"`*/
    public ж<int64> Generation; /*`json:"generation,omitempty"`*/
    public ж<int32> ResourceSliceCount; /*`json:"resourceSliceCount,omitempty"`*/
    public ж<int32> TotalDevices; /*`json:"totalDevices,omitempty"`*/
    public ж<int32> AllocatedDevices; /*`json:"allocatedDevices,omitempty"`*/
    public ж<int32> AvailableDevices; /*`json:"availableDevices,omitempty"`*/
    public ж<int32> UnavailableDevices; /*`json:"unavailableDevices,omitempty"`*/
    public ж<@string> NodeName; /*`json:"nodeName,omitempty"`*/
    public ж<@string> ValidationError; /*`json:"validationError,omitempty"`*/
    public slice<PartitionTypeStatusApplyConfiguration> PartitionSummary; /*`json:"partitionSummary,omitempty"`*/
    public ж<ShareableSummaryStatusApplyConfiguration> ShareableSummary; /*`json:"shareableSummary,omitempty"`*/
}

public static ж<PoolStatusApplyConfiguration> PoolStatus() {
    return Ꮡ(new PoolStatusApplyConfiguration());
}

internal static ж<PoolStatusApplyConfiguration> WithDriver⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Driver = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithPoolName⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PoolName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithGeneration⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithResourceSliceCount⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceSliceCount = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithTotalDevices⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.TotalDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithAllocatedDevices⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AllocatedDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithAvailableDevices⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.AvailableDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithUnavailableDevices⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UnavailableDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithNodeName⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.NodeName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithValidationError⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ValidationError = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithPartitionSummary⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжPartitionTypeStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithPartitionSummary");
        }
        b.PartitionSummary = append(b.PartitionSummary, values[i].Value);
    }
    return Ꮡb;
}

internal static ж<PoolStatusApplyConfiguration> WithShareableSummary⁔(/*this*/ ж<PoolStatusApplyConfiguration> Ꮡb, ж<ShareableSummaryStatusApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ShareableSummary = value;
    return Ꮡb;
}

} // end v1alpha3_package
