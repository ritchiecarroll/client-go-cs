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
using resource = global::go.k8s.io.apimachinery.pkg.api.resource_package;
using v1 = global::go.k8s.io.api.core.v1_package;

partial class v1_package {

partial struct EmptyDirVolumeSourceApplyConfiguration {
    public ж<corev1.StorageMedium> Medium; /*`json:"medium,omitempty"`*/
    public ж<resource.Quantity> SizeLimit; /*`json:"sizeLimit,omitempty"`*/
    public ж<int32> Mode; /*`json:"mode,omitempty"`*/
}

public static ж<EmptyDirVolumeSourceApplyConfiguration> EmptyDirVolumeSource() {
    return Ꮡ(new EmptyDirVolumeSourceApplyConfiguration());
}

internal static ж<EmptyDirVolumeSourceApplyConfiguration> WithMedium⁔(/*this*/ ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, corev1.StorageMedium valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Medium = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EmptyDirVolumeSourceApplyConfiguration> WithSizeLimit⁔(/*this*/ ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, resource.Quantity valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SizeLimit = Ꮡvalue;
    return Ꮡb;
}

internal static ж<EmptyDirVolumeSourceApplyConfiguration> WithMode⁔(/*this*/ ж<EmptyDirVolumeSourceApplyConfiguration> Ꮡb, int32 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.Mode = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
