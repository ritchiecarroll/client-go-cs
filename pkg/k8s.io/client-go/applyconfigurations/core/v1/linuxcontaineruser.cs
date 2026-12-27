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

using ꓸꓸꓸint64 = variadic<int64>;

partial class v1_package {

partial struct LinuxContainerUserApplyConfiguration {
    public ж<int64> UID; /*`json:"uid,omitempty"`*/
    public ж<int64> GID; /*`json:"gid,omitempty"`*/
    public slice<int64> SupplementalGroups; /*`json:"supplementalGroups,omitempty"`*/
}

public static ж<LinuxContainerUserApplyConfiguration> LinuxContainerUser() {
    return Ꮡ(new LinuxContainerUserApplyConfiguration());
}

internal static ж<LinuxContainerUserApplyConfiguration> WithUID⁔(/*this*/ ж<LinuxContainerUserApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.UID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LinuxContainerUserApplyConfiguration> WithGID⁔(/*this*/ ж<LinuxContainerUserApplyConfiguration> Ꮡb, int64 valueʗp) {
    ref var b = ref Ꮡb.DerefOrNull();
    ref var value = ref heap(valueʗp, out var Ꮡvalue);

    b.GID = Ꮡvalue;
    return Ꮡb;
}

internal static ж<LinuxContainerUserApplyConfiguration> WithSupplementalGroups⁔(/*this*/ ж<LinuxContainerUserApplyConfiguration> Ꮡb, params ꓸꓸꓸint64 valuesʗp) {
    var values = valuesʗp.sslice();
    ref var b = ref Ꮡb.DerefOrNull();

    foreach (var i in range(len(values))) {
        b.SupplementalGroups = append(b.SupplementalGroups, values[i]);
    }
    return Ꮡb;
}

} // end v1_package
