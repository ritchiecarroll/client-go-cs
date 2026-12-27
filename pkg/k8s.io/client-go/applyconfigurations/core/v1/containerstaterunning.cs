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

using metav1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;
using v1 = global::go.k8s.io.apimachinery.pkg.apis.meta.v1_package;

partial class v1_package {

partial struct ContainerStateRunningApplyConfiguration {
    public ж<metav1.Time> StartedAt; /*`json:"startedAt,omitempty"`*/
}

public static ж<ContainerStateRunningApplyConfiguration> ContainerStateRunning() {
    return Ꮡ(new ContainerStateRunningApplyConfiguration());
}

internal static ж<ContainerStateRunningApplyConfiguration> WithStartedAt⁔(/*this*/ ж<ContainerStateRunningApplyConfiguration> Ꮡb, metav1.Time valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.StartedAt = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
