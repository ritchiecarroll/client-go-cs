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

using types = global::go.k8s.io.apimachinery.pkg.types_package;

partial class v1beta2_package {

partial struct ResourceClaimConsumerReferenceApplyConfiguration {
    public ж<@string> APIGroup; /*`json:"apiGroup,omitempty"`*/
    public ж<@string> Resource; /*`json:"resource,omitempty"`*/
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<types.UID> UID; /*`json:"uid,omitempty"`*/
}

public static ж<ResourceClaimConsumerReferenceApplyConfiguration> ResourceClaimConsumerReference() {
    return Ꮡ(new ResourceClaimConsumerReferenceApplyConfiguration());
}

internal static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithAPIGroup⁔(/*this*/ ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.APIGroup = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithResource⁔(/*this*/ ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Resource = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithName⁔(/*this*/ ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceClaimConsumerReferenceApplyConfiguration> WithUID⁔(/*this*/ ж<ResourceClaimConsumerReferenceApplyConfiguration> Ꮡb, types.UID valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
