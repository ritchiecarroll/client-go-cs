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

partial struct ContainerResizePolicyApplyConfiguration {
    public ж<corev1.ResourceName> ResourceName; /*`json:"resourceName,omitempty"`*/
    public ж<corev1.ResourceResizeRestartPolicy> RestartPolicy; /*`json:"restartPolicy,omitempty"`*/
}

public static ж<ContainerResizePolicyApplyConfiguration> ContainerResizePolicy() {
    return Ꮡ(new ContainerResizePolicyApplyConfiguration());
}

internal static ж<ContainerResizePolicyApplyConfiguration> WithResourceName⁔(/*this*/ ж<ContainerResizePolicyApplyConfiguration> Ꮡb, corev1.ResourceName valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerResizePolicyApplyConfiguration> WithRestartPolicy⁔(/*this*/ ж<ContainerResizePolicyApplyConfiguration> Ꮡb, corev1.ResourceResizeRestartPolicy valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RestartPolicy = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
