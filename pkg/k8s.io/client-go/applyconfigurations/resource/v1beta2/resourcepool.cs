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

partial class v1beta2_package {

partial struct ResourcePoolApplyConfiguration {
    public ж<@string> Name; /*`json:"name,omitempty"`*/
    public ж<int64> Generation; /*`json:"generation,omitempty"`*/
    public ж<int64> ResourceSliceCount; /*`json:"resourceSliceCount,omitempty"`*/
}

public static ж<ResourcePoolApplyConfiguration> ResourcePool() {
    return Ꮡ(new ResourcePoolApplyConfiguration());
}

internal static ж<ResourcePoolApplyConfiguration> WithName⁔(/*this*/ ж<ResourcePoolApplyConfiguration> Ꮡb, @string valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Name = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolApplyConfiguration> WithGeneration⁔(/*this*/ ж<ResourcePoolApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Generation = Ꮡvalue;
    return Ꮡb;
}

internal static ж<ResourcePoolApplyConfiguration> WithResourceSliceCount⁔(/*this*/ ж<ResourcePoolApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.ResourceSliceCount = Ꮡvalue;
    return Ꮡb;
}

} // end v1beta2_package
