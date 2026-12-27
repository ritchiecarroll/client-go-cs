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

using ꓸꓸꓸstring = variadic<@string>;

partial class v1_package {

partial struct ContainerImageApplyConfiguration {
    public slice<@string> Names; /*`json:"names,omitempty"`*/
    public ж<int64> SizeBytes; /*`json:"sizeBytes,omitempty"`*/
}

public static ж<ContainerImageApplyConfiguration> ContainerImage() {
    return Ꮡ(new ContainerImageApplyConfiguration());
}

internal static ж<ContainerImageApplyConfiguration> WithNames⁔(/*this*/ ж<ContainerImageApplyConfiguration> Ꮡb, params ꓸꓸꓸstring valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.Names = append(b.Names, values[i]);
    }
    return Ꮡb;
}

internal static ж<ContainerImageApplyConfiguration> WithSizeBytes⁔(/*this*/ ж<ContainerImageApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.SizeBytes = Ꮡvalue;
    return Ꮡb;
}

} // end v1_package
