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

partial class v1beta2_package {

partial struct CapacityRequestPolicyRangeApplyConfiguration {
    public ж<resource.Quantity> Min; /*`json:"min,omitempty"`*/
    public ж<resource.Quantity> Max; /*`json:"max,omitempty"`*/
    public ж<resource.Quantity> Step; /*`json:"step,omitempty"`*/
}

public static ж<CapacityRequestPolicyRangeApplyConfiguration> CapacityRequestPolicyRange() {
    return Ꮡ(new CapacityRequestPolicyRangeApplyConfiguration());
}

internal static ж<CapacityRequestPolicyRangeApplyConfiguration> WithMin⁔(/*this*/ ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Min = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CapacityRequestPolicyRangeApplyConfiguration> WithMax⁔(/*this*/ ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Max = Ꮡvalue;
    return Ꮡb;
}

internal static ж<CapacityRequestPolicyRangeApplyConfiguration> WithStep⁔(/*this*/ ж<CapacityRequestPolicyRangeApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Step = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
