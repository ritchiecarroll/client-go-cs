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

namespace go.k8s.io.client_go.applyconfigurations.scheduling;

partial class v1alpha3_package {

partial struct WorkloadPodGroupResourceClaimApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<@string> ResourceClaimName; /*`json:"resourceClaimName,omitempty"`*/
    public ж<@string> ResourceClaimTemplateName; /*`json:"resourceClaimTemplateName,omitempty"`*/
}

public static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WorkloadPodGroupResourceClaim() {
    return Ꮡ(new WorkloadPodGroupResourceClaimApplyConfiguration());
}

internal static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithName⁔(/*this*/ ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithResourceClaimName⁔(/*this*/ ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceClaimName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<WorkloadPodGroupResourceClaimApplyConfiguration> WithResourceClaimTemplateName⁔(/*this*/ ж<WorkloadPodGroupResourceClaimApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceClaimTemplateName = Ꮡvalue;
    return Ꮡb;
}

} // end v1alpha3_package
