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
using ꓸꓸꓸresourceꓸQuantity = variadic<global::go.k8s.io.apimachinery.pkg.api.resource_package.Quantity>;

partial class v1beta1_package {

partial struct CapacityRequestPolicyApplyConfiguration {
    public ж<resource.Quantity> Default; /*`json:"default,omitempty"`*/
    public slice<resource.Quantity> ValidValues; /*`json:"validValues,omitempty"`*/
    public ж<CapacityRequestPolicyRangeApplyConfiguration> ValidRange; /*`json:"validRange,omitempty"`*/
}

public static ж<CapacityRequestPolicyApplyConfiguration> CapacityRequestPolicy() {
    return Ꮡ(new CapacityRequestPolicyApplyConfiguration());
}

internal static ж<CapacityRequestPolicyApplyConfiguration> WithDefault⁔(/*this*/ ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Default = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CapacityRequestPolicyApplyConfiguration> WithValidValues⁔(/*this*/ ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, params ꓸꓸꓸresourceꓸQuantity valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.ValidValues = append(b.ValidValues, values[i]);
    }
    return Ꮡb;
}

internal static ж<CapacityRequestPolicyApplyConfiguration> WithValidRange⁔(/*this*/ ж<CapacityRequestPolicyApplyConfiguration> Ꮡb, ж<CapacityRequestPolicyRangeApplyConfiguration> value) {
    ref var b = ref Ꮡb.DerefOrNull();

    b.ValidRange = value;
    return Ꮡb;
}

} // end v1beta1_package
