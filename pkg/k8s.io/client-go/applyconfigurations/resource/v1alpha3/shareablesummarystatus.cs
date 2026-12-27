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

using ꓸꓸꓸжShareableCapacityStatusApplyConfiguration = variadic<ж<v1alpha3_package.ShareableCapacityStatusApplyConfiguration>>;

partial class v1alpha3_package {

partial struct ShareableSummaryStatusApplyConfiguration {
    public ж<int32> FullyAvailableDevices; /*`json:"fullyAvailableDevices,omitempty"`*/
    public ж<int32> PartiallyAvailableDevices; /*`json:"partiallyAvailableDevices,omitempty"`*/
    public slice<ShareableCapacityStatusApplyConfiguration> Capacity; /*`json:"capacity,omitempty"`*/
}

public static ж<ShareableSummaryStatusApplyConfiguration> ShareableSummaryStatus() {
    return Ꮡ(new ShareableSummaryStatusApplyConfiguration());
}

internal static ж<ShareableSummaryStatusApplyConfiguration> WithFullyAvailableDevices⁔(/*this*/ ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.FullyAvailableDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ShareableSummaryStatusApplyConfiguration> WithPartiallyAvailableDevices⁔(/*this*/ ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.PartiallyAvailableDevices = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ShareableSummaryStatusApplyConfiguration> WithCapacity⁔(/*this*/ ж<ShareableSummaryStatusApplyConfiguration> Ꮡb, params ꓸꓸꓸжShareableCapacityStatusApplyConfiguration valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        if (values[i] == nil) {
            throw panic("nil value passed to WithCapacity");
        }
        b.Capacity = append(b.Capacity, values[i].Value);
    }
    return Ꮡb;
}

} // end v1alpha3_package
