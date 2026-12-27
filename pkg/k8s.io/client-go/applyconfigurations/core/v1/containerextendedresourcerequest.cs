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

partial struct ContainerExtendedResourceRequestApplyConfiguration {
    public ж<@string> ContainerName; /*`json:"containerName,omitempty"`*/
    public ж<@string> ResourceName; /*`json:"resourceName,omitempty"`*/
    public ж<@string> RequestName; /*`json:"requestName,omitempty"`*/
}

public static ж<ContainerExtendedResourceRequestApplyConfiguration> ContainerExtendedResourceRequest() {
    return Ꮡ(new ContainerExtendedResourceRequestApplyConfiguration());
}

internal static ж<ContainerExtendedResourceRequestApplyConfiguration> WithContainerName⁔(/*this*/ ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ContainerName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerExtendedResourceRequestApplyConfiguration> WithResourceName⁔(/*this*/ ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceName = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ContainerExtendedResourceRequestApplyConfiguration> WithRequestName⁔(/*this*/ ж<ContainerExtendedResourceRequestApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.RequestName = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
