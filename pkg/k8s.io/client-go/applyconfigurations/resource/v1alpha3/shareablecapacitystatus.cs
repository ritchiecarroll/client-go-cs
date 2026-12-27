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

using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;

partial class v1alpha3_package {

partial struct ShareableCapacityStatusApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<resource.Quantity> Total; /*`json:"total,omitempty"`*/
    public ж<resource.Quantity> Consumed; /*`json:"consumed,omitempty"`*/
    public ж<resource.Quantity> Available; /*`json:"available,omitempty"`*/
}

public static ж<ShareableCapacityStatusApplyConfiguration> ShareableCapacityStatus() {
    return Ꮡ(new ShareableCapacityStatusApplyConfiguration());
}

internal static ж<ShareableCapacityStatusApplyConfiguration> WithName⁔(/*this*/ ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ShareableCapacityStatusApplyConfiguration> WithTotal⁔(/*this*/ ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Total = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ShareableCapacityStatusApplyConfiguration> WithConsumed⁔(/*this*/ ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Consumed = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ShareableCapacityStatusApplyConfiguration> WithAvailable⁔(/*this*/ ж<ShareableCapacityStatusApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Available = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
