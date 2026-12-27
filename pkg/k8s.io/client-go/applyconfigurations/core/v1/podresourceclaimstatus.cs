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

namespace go.k8s.io.client_go.applyconfigurations.core;

partial class v1_package {

partial struct PodResourceClaimStatusApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty"`*/
}

public static ж<PodResourceClaimStatusApplyConfiguration> PodResourceClaimStatus() {
    return Ꮡ(new PodResourceClaimStatusApplyConfiguration());
}

internal static ж<PodResourceClaimStatusApplyConfiguration> WithName⁔(/*this*/ ж<PodResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<PodResourceClaimStatusApplyConfiguration> WithResourceClaimName⁔(/*this*/ ж<PodResourceClaimStatusApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceClaimName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
