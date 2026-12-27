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

using corev1 = global::go.k8s.io.api.core.v1_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct ResourceQuotaStatusApplyConfiguration {
    public ж<corev1.ResourceList> Hard; /*`json:"hard,omitempty"`*/
    public ж<corev1.ResourceList> Used; /*`json:"used,omitempty"`*/
}

public static ж<ResourceQuotaStatusApplyConfiguration> ResourceQuotaStatus() {
    return Ꮡ(new ResourceQuotaStatusApplyConfiguration());
}

internal static ж<ResourceQuotaStatusApplyConfiguration> WithHard⁔(/*this*/ ж<ResourceQuotaStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Hard = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourceQuotaStatusApplyConfiguration> WithUsed⁔(/*this*/ ж<ResourceQuotaStatusApplyConfiguration> Ꮡb, corev1.ResourceList valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Used = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
